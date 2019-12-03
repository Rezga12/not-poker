using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;

namespace GameLogic
{
    public class Seat
    {
        public event EventHandler PlayerOccupiedSeat;
        public int Number { get; }

        public Table Table { get; }

        public PlayerOnTable Player { get; private set; }

        public SeatState Status { get; private set; }    
        
        public Player Reserver { get; private set; }

        public Seat(int number, Table table)
        {
            Number = number;
            Table = table;
            Status = SeatState.IsEmpty;
        }

        public bool SitPlayer(PlayerOnTable player)
        {
            bool result = false;

            if (Player is null)
            {
                Player = player;
                ChangeState(SeatState.IsOccupied);
                Player.ChangeState(PlayerOnTableState.IsWaitingForNextHandToStart);
                PlayerOccupiedSeat?.Invoke(this, EventArgs.Empty);
                result = true;
            }

            return result;
        }

        public bool ReserveSeat(Player reserver)
        {
            bool result = false;

            if (Status == SeatState.IsEmpty)
            {
                ChangeState(SeatState.IsReserved);
                Reserver = reserver;
                result = true;
            }
            
            return result;
        }

        public void ChangeState(SeatState status)
        {
            Status = status;
        }
    }
}
