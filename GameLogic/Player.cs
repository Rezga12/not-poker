using System;
using System.Collections.Generic;
using GameLogic.Enums;

namespace GameLogic
{
    public class Player
    {
        public int Id { get; }

        public string Nickname { get; }

        public int TotalAmount { get; private set; }

        public List<PlayerOnTable> PlayerOnTables { get; }

        public Player(int id, string nickName, int totalAmount, List<PlayerOnTable> playerOnTables)
        {
            Id = id;
            Nickname = nickName;
            TotalAmount = totalAmount;
            PlayerOnTables = playerOnTables;
        }

        public void TakeSeat(Seat seat, int chipAmount, PlayerOnTable playerOnTable)
        {
            // PlayerOnTable player = new PlayerOnTable(this, chipAmount,seat);
            playerOnTable.ChipAmount = chipAmount;
            
            if (seat.SitPlayer(playerOnTable))
            {
                PlayerOnTables.Add(playerOnTable);
                SubstractAmount(chipAmount);
            }
        }

        private bool SubstractAmount(int amount)
        {
            bool result = false;

            if (TotalAmount >= amount)
            {
                TotalAmount -= amount;
                result = true;
            }

            return result;
        }

        #region Temporary Methods
        private string GetNickname() => "AKapanadze"; // TOCHANGE (Must grab value from Database)

        private int GetTotalAmount() => new Random().Next(100, 10000); // TOCHANGE (Must grab value from Database)

        private List<PlayerOnTable> GetPlayerOnTables() => new List<PlayerOnTable>(); // TOCHANGE (Must grab value from Database)
        #endregion
    }
}
