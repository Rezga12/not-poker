using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using GameLogic.Enums;

namespace GameLogic
{
    public class Hand
    {
        public event EventHandler OnHandFinished;
        public event EventHandler OnTurnFinished;

        public Timer HandFinishedTimer;
        
        public PlayerOnTable Dealer { get; set; }

        public PlayerOnTable SmallBlindPlayer { get; set; }
        
        public PlayerOnTable BigBlindPlayer { get; set; }

        public PlayerOnTable PlayerToAct { get; set; }

        public CashTable Table { get; }
        
        public PokerGame PokerGame { get; }

        public Random Random { get; set; }

        public int CurrentBetAmount { get; set; }

        public List<Pot> Pots { get; set; }

        public int MinRaise { get; set; }

        public int NumActivePlayers { get; set; }

        public Hand(CashTable table, PokerGame pokerGame)
        {
            Table = table;
            PokerGame = pokerGame;
            Random = new Random();
            Pots = new List<Pot> {new Pot()};
            
            HandFinishedTimer = new Timer()
            {
                Interval = 3000,
                AutoReset = false,
            };
        }

        public void Start()
        {    
            PokerGame.CurrentBettingRound = BettingRound.PreFlop;
            
            SetActivePlayerStatuses();
            Console.WriteLine("define Dealer");
            DefineDealer();
            
            if (PokerGame.HasAntes)
            {
                PostAntes();
            } 
            
            DefineBlinds();
            PostBlinds();
            
            
            PokerGame.ShuffleDeck();
            DealHoleCards();

            Table.InvokeGameInitHandler();

            NextPlayerTurn();
        }
       

        private PlayerOnTable GetNextPlayerToAct(out bool gameFinished)
        {
            var playerToAct = Dealer;
            gameFinished = false;

            if (PokerGame.CurrentBettingRound == BettingRound.PreFlop)
            {
                playerToAct = BigBlindPlayer;
            }

            if (PlayerToAct != null)
            {
                playerToAct = PlayerToAct;
            }

            var firstPlayerId = playerToAct.Player.Id;
            
            do
            {
                playerToAct = Table.GetNextReadyPlayer(playerToAct.Seat);

            } while (playerToAct.Player.Id != firstPlayerId && playerToAct.GameState != PlayerGameState.Active);

            var playersLeft = Table.Seats.Count(seat => seat.PlayerOnTable != null &&
                               seat.PlayerOnTable.State == PlayerOnTableState.Playing &&
                               seat.PlayerOnTable.GameState != PlayerGameState.Folded);
            gameFinished = playersLeft == 1;

            return playerToAct;
        }

        private void SetActivePlayerStatuses()
        {
            var nextPlayer = Table.GetFirstPlayer();
            var firstPlayerId = nextPlayer.Player.Id;

            do
            {
                nextPlayer.Seat.IsDealer = false;
                nextPlayer.HoleCards.Clear();
                
                
                if (nextPlayer.State == PlayerOnTableState.WaitingNextHandToSitOut || 
                    nextPlayer.ChipAmount == 0)
                {
                    nextPlayer.State = PlayerOnTableState.SittingOut;
                }

                if (nextPlayer.State == PlayerOnTableState.WaitingNextHandToStart)
                {
                    nextPlayer.State = PlayerOnTableState.Playing;
                }

                if (nextPlayer.State == PlayerOnTableState.Playing)
                {
                    nextPlayer.GameState = PlayerGameState.Active;
                    NumActivePlayers++;
                }

                nextPlayer = Table.GetNextPlayer(nextPlayer.Seat);
                
            } while (firstPlayerId != nextPlayer.Player.Id);
        }

        public void DefineDealer()
        {
            if (Table.DealerSeat is null)
            {
                ChooseDealerRandomly();
            }
            else
            {
                Dealer = Table.GetNextReadyPlayer(Table.DealerSeat);
                Console.WriteLine("Dealer: " + Dealer.Player.Nickname);
                Table.DealerSeat = Dealer.Seat;
            }

            Dealer.Seat.IsDealer = true;
        }

        public void DefineBlinds()
        {
            DefineSmallBLind();
            DefineBigBlind();
        }

        public void MergeBetWithPot(PlayerOnTable player)
        {    
            // TODO 
            Pots[0].Amount += player.CurrentRoundBetAmount;
            Pots[0].AddContestantPlayer(player);
            player.CurrentRoundBetAmount = 0;
        }

        private void ChooseDealerRandomly()
        {
            var steps = Random.Next() % Table.Seats.Length;
            var nextPlayer = Table.GetFirstPlayer();
            
            for (var i=0; i<steps; i++)
            {
                nextPlayer = Table.GetNextReadyPlayer(nextPlayer.Seat);
            }

            Dealer = nextPlayer;
            Table.DealerSeat = nextPlayer.Seat;
        }

        private void PostBlinds()
        {
            if (NumActivePlayers == 2)
            {
                var tempPlayer = SmallBlindPlayer;
                SmallBlindPlayer = BigBlindPlayer;
                BigBlindPlayer = tempPlayer;
            }
            
            PostSmallBlind(SmallBlindPlayer);
            PostBigBlind(BigBlindPlayer);
        }

        public void PostSmallBlind(PlayerOnTable player)
        {
            player.PostBlind(PokerGame.Stakes.SmallBlind);
        }

        public void PostBigBlind(PlayerOnTable player)
        {
            player.PostBlind(PokerGame.Stakes.BigBlind);
        }

        public void DefineSmallBLind()
        {
            SmallBlindPlayer = Table.GetNextReadyPlayer(Dealer.Seat);
        }

        public void DefineBigBlind()
        {
            BigBlindPlayer = Table.GetNextPlayer(SmallBlindPlayer.Seat);
            while (BigBlindPlayer.State != PlayerOnTableState.Playing && BigBlindPlayer.State != PlayerOnTableState.WaitingBigBlindToStart)
            {
                if (BigBlindPlayer.State == PlayerOnTableState.WaitingBigBlindToSitOut)
                {
                    BigBlindPlayer.State = PlayerOnTableState.SittingOut;
                }
                
                BigBlindPlayer = Table.GetNextPlayer(BigBlindPlayer.Seat);
            }

            if (BigBlindPlayer.State == PlayerOnTableState.WaitingBigBlindToStart)
            {
                BigBlindPlayer.State = PlayerOnTableState.Playing;
            }
        }

        public void PostAntes()
        {
            Console.WriteLine("Antes Posted");
        }

        public void DealHoleCards()
        {
            for (int i = 0; i < PokerGame.HoleCardCount; i++)
            {
                var playerOnTable = Table.GetNextReadyPlayer(Dealer.Seat);
                var firstPlayerSeatNumber = playerOnTable.Seat.Number;

                do
                {
                    var card = PokerGame.GetNextCard();
                    playerOnTable.ReceiveCard(card);
                    playerOnTable = Table.GetNextReadyPlayer(playerOnTable.Seat);
                    
                } while (firstPlayerSeatNumber != playerOnTable.Seat.Number);
            }
        }
        
        public void ProceedGameAfterAction()
        {
            Table.InvokeTableUpdateHandler();

            if (IsRoundFinished())
            {
                PrepareForNextRound();
                var allPlayersFolded = AllPlayersFolded();

                if (!allPlayersFolded)
                {
                    PokerGame.DealWindowCards();
                }
                
                Table.InvokeTableUpdateHandler();

                if (EarlyShowdown())
                {
                    while (PokerGame.CurrentBettingRound != BettingRound.Showdown)
                    {
                        PrepareForNextRound();
                        PokerGame.DealWindowCards();
                        Table.InvokeTableUpdateHandler();
                    }
                }

                if (allPlayersFolded || PokerGame.CurrentBettingRound == BettingRound.Showdown)
                {
                    DetermineWinners();
                    
                    if (PokerGame.CurrentBettingRound == BettingRound.Showdown)
                    {
                        OpenCards();
                    }

                    Table.InvokeTableUpdateHandler();
                    Table.StartHandTimer();
                    
                    return;
                }
            }
            
            NextPlayerTurn();
        }

        private void OpenCards()
        {
            
        }

        private bool EarlyShowdown()
        {
            return GetUnfoldedPlayerCount() > 1 && GetActivePlayerCount() <= 1;
        }

        public void NextPlayerTurn()
        {
            PlayerToAct = GetNextPlayerToAct(out var handFinished);
            Table.NotifyPlayerAboutHisTurn(PlayerToAct);
        }

        public void Finish()
        {
            SetActivePlayerStatuses();
            PokerGame.WindowCards.Clear();
        }

        private void DetermineWinners()
        {
            foreach (var pot in Pots)
            {
                DetermineWinnerForPot(pot);
            }
        }

        private void DetermineWinnerForPot(Pot pot)
        {
            var activeContestantPlayers = pot.ContestantPlayers.Where(player => player.GameState != PlayerGameState.Folded).ToList();

            PlayerOnTable winner;
            
            if (activeContestantPlayers.Count == 1)
            {
                winner = activeContestantPlayers.First();
            }
            else
            {
                winner = activeContestantPlayers.OrderBy(player => new CombinationContainer(PokerGame.WindowCards, player.HoleCards)).Last();
            }
            
            Console.WriteLine("this is winner: " + winner.Player.Nickname);
                
            winner.GetWinningPot(pot.Amount);
            pot.Amount = 0;
        }

        private void PrepareForNextRound()
        {
            if (PokerGame.CurrentBettingRound != BettingRound.Showdown)
            {
                PokerGame.CurrentBettingRound = PokerGame.CurrentBettingRound.Next();
            }
            
            PlayerToAct = null;
            CurrentBetAmount = 0;
            Table.ActivePlayersMap((player) => player.PrepareForNextRound());
        }

        public List<ActionType> GetAvailableActions(PlayerOnTable playerOnTable)
        {
            var actionList = new List<ActionType>();

            if (PokerGame.CurrentBettingRound != BettingRound.Showdown)
            {
                actionList.Add(ActionType.Fold);

                if (CurrentBetAmount < playerOnTable.ChipAmount + playerOnTable.CurrentRoundBetAmount)
                {
                    actionList.Add(CurrentBetAmount == 0 ? ActionType.Bet : ActionType.Raise);
                }

                actionList.Add(playerOnTable.CurrentRoundBetAmount == CurrentBetAmount ? ActionType.Check : ActionType.Call);
            }

            return actionList;
        }

        private int GetUnfoldedPlayerCount()
        {
            return Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null &&
                       player.State == PlayerOnTableState.Playing &&
                       player.GameState != PlayerGameState.Folded;
            });
        }

        private int GetActivePlayerCount()
        {
            return Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null &&
                       player.State == PlayerOnTableState.Playing &&
                       player.GameState == PlayerGameState.Active;
            });
        }

        private bool AllPlayersFolded()
        {
            return GetUnfoldedPlayerCount() == 1;
        }

        public void RemoveFromAllPots(PlayerOnTable playerOnTable)
        {
            foreach (var pot in Pots)
            {
                pot.ContestantPlayers.Remove(playerOnTable);
            }
        }

        public bool IsRoundFinished() 
        {
            var playersToActCount = Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null && 
                       player.State == PlayerOnTableState.Playing &&
                       (player.CurrentRoundBetAmount < Table.CurrentHand.CurrentBetAmount &&
                       player.GameState == PlayerGameState.Active ||
                       !player.HasActedThisRound);
            });

            var unfoldedPlayerCount = GetUnfoldedPlayerCount();
            
            Console.WriteLine("unfolded player count: " + unfoldedPlayerCount);

            return unfoldedPlayerCount == 1 || playersToActCount == 0;
        }
        

        public int GetCallAmount(PlayerOnTable playerOnTable)
        {
            return Table.CurrentHand.CurrentBetAmount -  playerOnTable.CurrentRoundBetAmount;
        }


    }
}