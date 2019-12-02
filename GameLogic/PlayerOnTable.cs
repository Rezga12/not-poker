using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    public class PlayerOnTable
    {
        public Player Player { get; }
        public Seat Seat { get; }
        public int ChipAmount { get; set; }

        public PlayerOnTable(Player player, int chipAmount, Seat seat)
        {
            Player = player;
            ChipAmount = chipAmount;
            Seat = seat;
        }
    }
}
