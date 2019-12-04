using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;

namespace GameLogic
{
    public class Table
    {
        private int minBigBlindsToSit;
        private int maxBigBlindsToSit;

        public int Id { get; }
        
        public TableState TableState { get; set; }
        public string Name { get; }

        public PokerGame PokerGame { get; }

        public Seat[] Seats { get; }

        public int MaxSeats => Seats.Length;

        public int MinBuyIn => PokerGame.Stakes.BigBlind * minBigBlindsToSit;

        public int MaxBuyIn => PokerGame.Stakes.BigBlind * maxBigBlindsToSit;

        public bool IsFull => GetPlayerCount() == MaxSeats;

        public bool IsEmpty => GetPlayerCount() == 0;

        public StartGameTimer MainTimer { get; set; }

        public Table(int id, string name, PokerGame gameType, int maxSeats, int minBigBlindsToSit, int maxBigBlindsToSit)
        {
            Id = id;
            Name = name;
            PokerGame = gameType;
            Seats = GetInitializedSeats(maxSeats);

            this.minBigBlindsToSit = minBigBlindsToSit;
            this.maxBigBlindsToSit = maxBigBlindsToSit;

            TableState = TableState.IsWaiting;
            
            MainTimer = new StartGameTimer(this);
        }

        private Seat[] GetInitializedSeats(int maxSeats)
        {
            Seat[] seats = new Seat[maxSeats];

            for (int i = 0; i < seats.Length; i++)
            {
                seats[i] = new Seat(i + 1, this);
                seats[i].PlayerOccupiedSeat += (object o, EventArgs e) => {StartGameTimer();};
            }

            return seats;
        }

        private int GetPlayerCount()
        {
            if (Seats == null)
            {
                return 0;
            }                

            int count = 0;

            foreach (var seat in Seats)
            {
                if (seat.Status == SeatStatus.IsOccupied)
                {
                    count++;
                }
            }

            return count;
        }

        private void StartGameTimer()
        {
            MainTimer.Start();
        }

        public void CheckStartGame()
        {
            if (AvailableToStart())
            {
                Run();
            }
        }
        
        // TODO
        public void Run()
        {
            TableState = TableState.IsPlaying;
            Console.WriteLine(123);
        }

        private bool AvailableToStart()
        {
            return TableState == TableState.IsWaiting && GetPlayerCount() > 1;
        }
    }
}
