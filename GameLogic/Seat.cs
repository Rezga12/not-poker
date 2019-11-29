using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;

namespace GameLogic
{
    public class Seat
    {
        public int Number { get; }
        public Table Table { get; }
        public PlayerOnTable Player { get; private set; }
        public SeatStatus Status { get; private set; }

        public Seat(int number, Table table)
        {
            Number = number;
            Table = table;
            Status = SeatStatus.IsEmpty;
        }

        public bool TrySitPlayer(Player player)
        {
            bool result = false;

            return result;
        }


        public bool ReserveSeat()
        {
            bool result = false;

            if (Status == SeatStatus.IsEmpty)
            {
                ChangeStatus(SeatStatus.IsReserved);
                result = true;
            }

            return result;
        }

        public void ChangeStatus(SeatStatus status)
        {
            Status = status;
        }
    }
}
