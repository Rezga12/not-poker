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

        public int NumActivePlayers => ActivePlayers.Count;

        public List<PlayerOnTable> ActivePlayers { get; set; }

        public int Pot { get; set; }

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
            var result = Table.GetNextReadyPlayer(BigBlindPlayer.Seat);
            if (PlayerToAct != null)
            {
                result = Table.GetNextReadyPlayer(PlayerToAct.Seat);
            }

            return result;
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
            player.Bet(PokerGame.Stakes.SmallBlind);
        }

        public void PostBigBlind(PlayerOnTable player)
        {
            player.Bet(PokerGame.Stakes.BigBlind);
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
            PlayerToAct = GetNextPlayerToAct();
            PlayerToAct.WaitForPlayTurn();
        }
    }
}