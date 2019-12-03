using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;

namespace GameLogic
{
    public class PlayerOnTable
    {
        public Player Player { get; }

        public Seat Seat { get; }

        public int ChipAmount { get; set; }

        public PlayerOnTableState State { get; private set; }

        public PlayerOnTable(Player player, int chipAmount, Seat seat)
        {
            Player = player;
            ChipAmount = chipAmount;
            Seat = seat;
            State = PlayerOnTableState.None;
        }

        public void ChangeState(PlayerOnTableState state)
        {
            State = state;
        }
    }
}
