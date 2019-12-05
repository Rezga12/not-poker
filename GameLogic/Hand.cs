using System;
using System.Collections.Generic;
using GameLogic.Enums;

namespace GameLogic
{
    public class Hand
    {
        public event EventHandler OnHandFinished;

        //public bool Is { get; set; }

        public PlayerOnTable Dealer { get; set; }
        
        public Seat DealerSeat { get; set; }

        public PlayerOnTable SmallBlindPlayer { get; set; }
        
        public PlayerOnTable BigBlindPlayer { get; set; }

        public Deck Deck { get; set; }
        
        public CashTable Table { get; }
        
        public PokerGame PokerGame { get; }

        public Random Random { get; set; }

        public List<PlayerOnTable> ActivePlayers { get; set; }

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
            DefineActivePlayers();
            PostBlinds();
            DealHoleCards();
        }

        private void SetActivePlayerStatuses()
        {
            for (int i=0;i<Table.Seats.Length;i++)
            {
                var playerOnTable = Table.Seats[i].PlayerOnTable;
                if (playerOnTable.State == PlayerOnTableState.WaitingNextHandToSitOut)
                {
                    playerOnTable.State = PlayerOnTableState.SittingOut;
                }

                if (playerOnTable.State == PlayerOnTableState.WaitingNextHandToStart)
                {
                    playerOnTable.State = PlayerOnTableState.Playing;
                }
            }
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
        }

        public void DefineActivePlayers()
        {
            var activePlayer = Table.GetNextReadyPlayer(BigBlindPlayer.Seat);
            var firstPlayerId = activePlayer.Player.Id;
            Console.WriteLine("veguin");
            do
            {
                Console.WriteLine(123);
                ActivePlayers.Add(activePlayer);
                activePlayer = Table.GetNextReadyPlayer(activePlayer.Seat);

            } while (firstPlayerId != activePlayer.Player.Id);
            Console.WriteLine("end");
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
            if (ActivePlayers.Count == 2)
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
            // TODO player.posBlind();
            Console.WriteLine($"Small blind: {SmallBlindPlayer.Player.Nickname}");
            Console.WriteLine($"Big blind: {BigBlindPlayer.Player.Nickname}");
            Console.WriteLine();
            Console.WriteLine($"Dealer: {Dealer.Player.Nickname}");
        }

        public void PostBigBlind(PlayerOnTable player)
        {
            // TODO player.posBlind();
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
                // TODO post big blind 
            }
        }

        public void PostAntes()
        {
            Console.WriteLine("Antes Posted");
        }

        public void DealHoleCards()
        {
            Console.WriteLine(PokerGame.HoleCardCount);
        }
    }
}