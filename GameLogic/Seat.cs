using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;
using GameLogic.Table;

namespace GameLogic
{
    public class Seat
    {
        public event EventHandler PlayerOccupiedSeat;
        public int Number { get; }

        public TableBase Table { get; }

        public PlayerOnTable PlayerOnTable { get; set; }

        public bool IsDealer { get; set; }

        public SeatState Status { get; set; }    
        
        public Player Reserver { get; set; }

        public Seat(int number, TableBase table)
        {
            Number = number;
            Table = table;
            Status = SeatState.IsEmpty;
        }

        public bool SitPlayer(PlayerOnTable player)
        {
            bool result = false;

            if (Reserver.Id == player.Player.Id && Status == SeatState.IsReserved)
            {
                PlayerOnTable = player;
                ChangeState(SeatState.IsOccupied);
                Table.NumPlayers++;
                // Must Get Status (WaitingNextHandToStart or WaitingBigBlindToStart) From Settings
                PlayerOnTable.ChangeState(PlayerOnTableState.WaitingNextHandToStart);
                
                Console.WriteLine("players: " + Table.NumPlayers);
                Console.WriteLine("game: " + Table.TableState);
                if (Table.NumPlayers > 1 && Table.TableState == TableState.WaitingGame)
                {    
                    Console.WriteLine("invokeStartimer");
                    Table.StartGameTimer();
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

        public bool EmptySeat()
        {
            bool result = false;

            if (Status != SeatState.IsEmpty)
            {
                Status = SeatState.IsEmpty;
                result = true;
                PlayerOnTable.Player.RemoveFromList(PlayerOnTable);
                PlayerOnTable = null;
                Table.NumPlayers--;
            }

            return result;
        }

        public void ChangeState(SeatState status)
        {
            Status = status;
        }
    }
}
