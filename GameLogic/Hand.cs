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

        public PlayerOnTable Dealer { get; set; }
        

        public PlayerOnTable SmallBlindPlayer { get; set; }
        
        public PlayerOnTable BigBlindPlayer { get; set; }

        public PlayerOnTable PlayerToAct { get; set; }

        public Deck Deck { get; set; }
        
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
            Deck = new Deck(pokerGame);
            Random = new Random();
            Pots = new List<Pot>();
            Pots.Add(new Pot());
        }

        public void Start()
        {
            SetActivePlayerStatuses();
            DefineDealer();
            
            if (PokerGame.HasAntes)
            {
                PostAntes();
            } 
            
            DefineBlinds();
            PostBlinds();
            DealHoleCards();

            Table.InvokeGameInitHandler();
            PokerGame.CurrentBettingRound = BettingRound.PreFlop;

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
                               seat.PlayerOnTable.GameState == PlayerGameState.Active);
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
                
                if (nextPlayer.State == PlayerOnTableState.WaitingNextHandToSitOut)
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
                nextPlayer = Table.GetNextActivePlayer(nextPlayer.Seat);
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
            Deck.Shuffle();

            for (int i = 0; i < PokerGame.HoleCardCount; i++)
            {
                var playerOnTable = Table.GetNextActivePlayer(Dealer.Seat);
                var firstPlayerSeatNumber = playerOnTable.Seat.Number;

                do
                {
                    var card = Deck.TakeCard();
                    playerOnTable.ReceiveCard(card);
                    playerOnTable = Table.GetNextActivePlayer(playerOnTable.Seat);
                } while (firstPlayerSeatNumber != playerOnTable.Seat.Number);
            }
        }

        public void NextPlayerTurn()
        {
            if (IsRoundFinished())
            {    
                PrepareForNextRound();
            }
            
            Console.WriteLine(PokerGame.CurrentBettingRound);
            
            PlayerToAct = GetNextPlayerToAct(out var handFinished);

            if (handFinished)
            {
                DetermineWinners();
                Finish();
                OnHandFinished?.Invoke(this,new EventArgs());
            }
            else
            {
                Table.NotifyPlayerAboutHisTurn(PlayerToAct);
            }
        }

        private void Finish()
        {
            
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

            if (activeContestantPlayers.Count() == 1)
            {
                var winner = activeContestantPlayers.First();
                Console.WriteLine("winner: " + winner.Player.Nickname);
                winner.GetWinningPot(pot.Amount);
                Console.WriteLine(winner.ChipAmount);
            }
            else
            {
                
            }
        }

        private void PrepareForNextRound()
        {
            PokerGame.CurrentBettingRound = PokerGame.CurrentBettingRound.Next();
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

                actionList.Add(CurrentBetAmount == 0 ? ActionType.Bet : ActionType.Raise);

                actionList.Add(playerOnTable.CurrentRoundBetAmount == CurrentBetAmount ? ActionType.Check : ActionType.Call);
            }

            return actionList;
        }

        public bool IsRoundFinished()
        {
            var activePlayerCount = Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null && 
                       player.State == PlayerOnTableState.Playing &&
                       (player.CurrentRoundBetAmount < Table.CurrentHand.CurrentBetAmount &&
                       player.GameState == PlayerGameState.Active ||
                       !player.HasActedThisRound);
            });
            
            var unfoldedPlayerCount = Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null &&
                       player.State == PlayerOnTableState.Playing &&
                       player.GameState != PlayerGameState.Folded;
            });
            
            Console.WriteLine("unfolded player count: " + unfoldedPlayerCount);

            return unfoldedPlayerCount == 1 || activePlayerCount == 0;
        }
        

        public int GetCallAmount(PlayerOnTable playerOnTable)
        {
            return Table.CurrentHand.CurrentBetAmount -  playerOnTable.CurrentRoundBetAmount;
        }
    }
}