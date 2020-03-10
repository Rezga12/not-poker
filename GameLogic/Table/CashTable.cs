using System;
using System.Linq;
using System.Timers;
using GameLogic.Enums;
using GameLogic.Timers;

namespace GameLogic.Table
{
    public class CashTable : TableBase
    { 

        public CashTable(int id, string name, PokerGame gameType, int maxSeats, int minBigBlindsToSit, int maxBigBlindsToSit):base(id, name, gameType ,maxSeats)
        {
            TimeToAct = 15000;

            _minBigBlindsToSit = minBigBlindsToSit;
            _maxBigBlindsToSit = maxBigBlindsToSit;

            MainTimer.Elapsed += (sender, args) => RunIfPossible();
        }

        public override void PlayerOccupiedSeatHandler()
        {
            StartGameTimer();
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
                InvokeStandFromSeat(playerOnTable, seat.Table.Id);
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

        public override Stakes GetStakes()
        {
            return PokerGame.Stakes;
        }
    }
}
