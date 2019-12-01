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

        public string Name { get; }

        public PokerGameType GameType { get; }

        public Seat[] Seats { get; }

        public int MaxSeats => Seats.Length;

        public int MinBuyIn => GameType.Stakes.BigBlind * minBigBlindsToSit;

        public int MaxBuyIn => GameType.Stakes.BigBlind * maxBigBlindsToSit;

        public bool IsFull => GetPlayerCount() == MaxSeats;

        public bool IsEmpty => GetPlayerCount() == 0;

        public Table(int id, string name, PokerGameType gameType, int maxSeats, int minBigBlindsToSit, int maxBigBlindsToSit)
        {
            Id = id;
            Name = name;
            GameType = gameType;
            Seats = GetInitializedSeats(maxSeats);

            this.minBigBlindsToSit = minBigBlindsToSit;
            this.maxBigBlindsToSit = maxBigBlindsToSit;
        }

        private Seat[] GetInitializedSeats(int maxSeats)
        {
            Seat[] seats = new Seat[maxSeats];

            for (int i = 0; i < seats.Length; i++)
            {
                seats[i] = new Seat(i + 1, this);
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
        
        // TODO
        public void Run()
        {

        }
    }
}
