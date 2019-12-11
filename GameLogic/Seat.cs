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

        public CashTable Table { get; }

        public PlayerOnTable PlayerOnTable { get; private set; }

        public bool IsDealer { get; set; }

        public SeatState Status { get; private set; }    
        
        public Player Reserver { get; private set; }

        public Seat(int number, CashTable table)
        {
            Number = number;
            Table = table;
            Status = SeatState.IsEmpty;
        }

        public bool SitPlayer(PlayerOnTable player)
        {
            bool result = false;

            if (Reserver.Id == player.Player.Id && PlayerOnTable is null)
            {
                PlayerOnTable = player;
                ChangeState(SeatState.IsOccupied);
                Table.NumPlayers++;
                // Must Get Status (WaitingNextHandToStart or WaitingBigBlindToStart) From Settings
                PlayerOnTable.ChangeState(PlayerOnTableState.WaitingNextHandToStart);
                
                if (Table.NumPlayers > 1 && Table.TableState == TableState.WaitingGame)
                {
                    PlayerOccupiedSeat?.Invoke(this, EventArgs.Empty);
                }
                
                result = true;
                
            }

            return result;
        }

        public bool ReserveSeat(Player player)
        {
            bool result = false;

            if (Status == SeatState.IsEmpty)
            {
                ChangeState(SeatState.IsReserved);
                Reserver = player;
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
