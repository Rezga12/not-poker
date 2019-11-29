using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    public class PlayerOnTable
    {
        public Player Player { get; }

        public int ChipAmount { get; }

        public PlayerOnTable(Player player, int chipAmount)
        {
            Player = player;
            ChipAmount = chipAmount;
        }
    }
}
