using System;
using System.Linq;
using System.Timers;
using GameLogic.Enums;
using GameLogic.Timers;

namespace GameLogic.Table
{
    public class CashTable : TableBase
    { 
        private readonly int _minBigBlindsToSit;
        private readonly int _maxBigBlindsToSit;
        
        public int MinBuyIn => PokerGame.Stakes.BigBlind * _minBigBlindsToSit;
        public int MaxBuyIn => PokerGame.Stakes.BigBlind * _maxBigBlindsToSit;

        public CashTable(int id, string name, PokerGame gameType, int maxSeats, int minBigBlindsToSit, int maxBigBlindsToSit):base(id, name, gameType ,maxSeats)
        {
            TimeToAct = 15000;

            _minBigBlindsToSit = minBigBlindsToSit;
            _maxBigBlindsToSit = maxBigBlindsToSit;

            MainTimer.Elapsed += (sender, args) => RunIfPossible();

            Seats = GetInitializedSeats(maxSeats);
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
        
        public override void RunIfPossible()
        {
            Console.WriteLine("Run IF Possible");
            CurrentHand?.Finish();
            CurrentHand = null;
            SitOutPlayersMap((playerOnTable) =>
            {
                var seat = playerOnTable.Seat;
                seat.EmptySeat();
                InvokeStandFromSeat(playerOnTable);
            });

            
            if (GetReadyPlayerCount() > 1)
            {
                Console.WriteLine("Available");
                Run();
            }
            else
            {
                Console.WriteLine("Not available");
                TableState = TableState.WaitingGame;
                InvokeTableUpdateHandler();
            }
        }
    }
}
