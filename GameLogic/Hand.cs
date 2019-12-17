using System;
using System.Collections.Generic;
using System.Timers;
using GameLogic.Enums;

namespace GameLogic
{
    public class Hand
    {
        public event EventHandler OnHandFinished;

        public event EventHandler OnTurnFinished;

        public PlayerOnTable Dealer { get; set; }
        
        public Seat DealerSeat { get; set; }

        public PlayerOnTable SmallBlindPlayer { get; set; }
        
        public PlayerOnTable BigBlindPlayer { get; set; }

        public PlayerOnTable PlayerToAct { get; set; }

        public Deck Deck { get; set; }
        
        public CashTable Table { get; }
        
        public PokerGame PokerGame { get; }

        public Random Random { get; set; }

        public int CurrentBetAmount { get; set; }

        public int NumActivePlayers => ActivePlayers.Count;

        public List<PlayerOnTable> ActivePlayers { get; set; }

        public int Pot { get; set; }

        public int MinRaise { get; set; }

        public Hand(CashTable table, PokerGame pokerGame)
        {
            Table = table;
            PokerGame = pokerGame;
            Deck = new Deck(pokerGame);
            Random = new Random();
            ActivePlayers = new List<PlayerOnTable>();
        }

        public void Play()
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
            PokerGame.StartNextRound();

            NextPlayerTurn();
        }

        private PlayerOnTable GetNextPlayerToAct()
        {
            PlayerOnTable playerToAct;

            if (PokerGame.CurrentBettingRound == BettingRound.PreFlop)
            {
                playerToAct = PlayerToAct is null ? Table.GetNextReadyPlayer(BigBlindPlayer.Seat) : Table.GetNextReadyPlayer(PlayerToAct.Seat);
            }
            else
            {
                playerToAct = PlayerToAct is null ? Table.GetNextReadyPlayer(DealerSeat) : Table.GetNextReadyPlayer(PlayerToAct.Seat);
            }

            return playerToAct;
        }

        private void SetActivePlayerStatuses()
        {
            var nextPlayer = Table.GetFirstPlayer();
            var firstPlayerId = nextPlayer.Player.Id;
            ActivePlayers.Clear();

            do
            {    
                nextPlayer = Table.GetNextPlayer(nextPlayer.Seat);
                nextPlayer.Seat.IsDealer = false;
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
                    ActivePlayers.Add(nextPlayer);
                }
            } while (firstPlayerId != nextPlayer.Player.Id);
        }

        public void DefineDealer()
        {
            if (Dealer is null)
            {
                ChooseDealerRandomly();
            }
            else
            {
                Dealer = Table.GetNextReadyPlayer(DealerSeat);
                DealerSeat = Dealer.Seat;
            }

            Dealer.Seat.IsDealer = true;
        }

        public void DefineBlinds()
        {
            DefineSmallBLind();
            DefineBigBlind();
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
            DealerSeat = nextPlayer.Seat;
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
            SmallBlindPlayer = Table.GetNextReadyPlayer(DealerSeat);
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
                ActivePlayers.Add(BigBlindPlayer);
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
            
            PlayerToAct = GetNextPlayerToAct();
            PlayerToAct.WaitForPlayTurn();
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

            if (PokerGame.CurrentBettingRound != BettingRound.Showdown && !playerOnTable.IsAllin)
            {
                actionList.Add(ActionType.Fold);

                actionList.Add(CurrentBetAmount == 0 ? ActionType.Bet : ActionType.Raise);

                actionList.Add(playerOnTable.CurrentRoundBetAmount == CurrentBetAmount ? ActionType.Check : ActionType.Call);
            }

            return actionList;
        }

        public bool IsRoundFinished()
        {
            var playerOnTable = Table.GetFirstReadyPlayer();
            var firstPlayerId = playerOnTable.Player.Id;
            var result = true;

            do
            {
                if (playerOnTable.CurrentRoundBetAmount < Table.CurrentHand.CurrentBetAmount && 
                    !playerOnTable.IsAllin || 
                    !playerOnTable.HasActedThisRound)
                {    
                    
                    result = false;
                    break;
                }
                
                playerOnTable = Table.GetNextReadyPlayer(playerOnTable.Seat);
            } while (playerOnTable.Player.Id != firstPlayerId);
            
            return result;
        }
        

        public int GetCallAmount(PlayerOnTable playerOnTable)
        {
            return Table.CurrentHand.CurrentBetAmount -  playerOnTable.CurrentRoundBetAmount;
        }
    }
}