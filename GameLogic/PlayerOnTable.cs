using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    public class PlayerOnTable
    {
        public Player Player { get; }

        public int ChipsAmount { get; }

        public PlayerOnTable(Player player, int chipAmount)
        {
            Player = player;
            ChipsAmount = chipAmount;
        }
    }
}
