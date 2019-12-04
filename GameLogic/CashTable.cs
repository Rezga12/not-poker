using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLogic.Enums;

namespace GameLogic
{
    public class CashTable
    {
        private int minBigBlindsToSit;
        private int maxBigBlindsToSit;

        public int Id { get; }
        
        public TableState TableState { get; private set; }
        
        public string Name { get; }

        public PokerGame PokerGame { get; }

        public Seat[] Seats { get; }

        public int MaxSeats => Seats.Length;

        public int MinBuyIn => PokerGame.Stakes.BigBlind * minBigBlindsToSit;

        public int MaxBuyIn => PokerGame.Stakes.BigBlind * maxBigBlindsToSit;

        public bool IsFull => GetPlayerCount() == MaxSeats;

        public bool IsEmpty => GetPlayerCount() == 0;

        public StartGameTimer MainTimer { get; }

        public Hand CurrentHand { get; private set; }

        public CashTable(int id, string name, PokerGame gameType, int maxSeats, int minBigBlindsToSit, int maxBigBlindsToSit)
        {
            Id = id;
            Name = name;
            PokerGame = gameType;
            Seats = GetInitializedSeats(maxSeats);

            this.minBigBlindsToSit = minBigBlindsToSit;
            this.maxBigBlindsToSit = maxBigBlindsToSit;

            TableState = TableState.WaitingGame;
            MainTimer = new StartGameTimer(this);
            TableState = TableState.WaitingGame;
        }

        private Seat[] GetInitializedSeats(int maxSeats)
        {
            Seat[] seats = new Seat[maxSeats];

            for (int i = 0; i < seats.Length; i++)
            {
                seats[i] = new Seat(i + 1, this);
                seats[i].PlayerOccupiedSeat += (object o, EventArgs e) => { StartGameTimer(); };
            }

            return seats;
        }

        private int GetPlayerCount()
        {
            return Seats?.Count(seat => seat.Status == SeatState.IsOccupied) ?? 0;
        }
        
        private int GetReadyPlayerCount()
        {    
            return Seats?.Count(seat => seat.PlayerOnTable != null && seat.PlayerOnTable.State == PlayerOnTableState.WaitingNextHandToStart) ?? 0;
        }

        private void StartGameTimer()
        {
            MainTimer.Start();
        }

        public void RunIfPossible()
        {    
            if (AvailableToStart())
            {
                Run();
            }
        }
        
        // TODO
        private void Run()
        {
            TableState = TableState.GameInProgress;
            CurrentHand = new Hand(this, PokerGame);
            CurrentHand.OnHandFinished += (object sender, EventArgs e) => { Task.Run(RunIfPossible); };
            
            CurrentHand.Play();
        }

        private bool AvailableToStart()
        {
            return TableState == TableState.WaitingGame && GetReadyPlayerCount() > 1;
        }

        public Seat GetNextSeat(Seat previousSeat)
        {
            var nextSeatNumber = (previousSeat.Number + 1) % Seats.Length;
            return Seats[nextSeatNumber];
        }
        
        public PlayerOnTable GetNextPlayer(PlayerOnTable playerOnTable)
        {
            var nextSeat = GetNextSeat(playerOnTable.Seat);
            while (nextSeat.Status != SeatState.IsOccupied)
            {
                nextSeat = GetNextSeat(nextSeat);
            }

            return nextSeat.PlayerOnTable;
        }

        public PlayerOnTable GetNextActivePlayer(PlayerOnTable previousActivePlayer)
        {
            var nextPlayer = GetNextPlayer(previousActivePlayer);
            while (nextPlayer.State != PlayerOnTableState.Playing)
            {
                nextPlayer = GetNextPlayer(nextPlayer);
            }

            return nextPlayer;
        }
    }
}
