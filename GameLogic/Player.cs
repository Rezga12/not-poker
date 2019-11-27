using System;
using System.Collections.Generic;
using GameLogic.Enums;

namespace GameLogic
{
    public class Player
    {
        public string Nickname { get; }
        public int TotalAmount { get; }
        public List<PlayerOnTable> PlayerOnTables { get; }

        public Player(string nickName, int totalAmount, List<PlayerOnTable> playerOnTables)
        {
            Nickname = nickName;
            TotalAmount = totalAmount;
            PlayerOnTables = playerOnTables;
        }

        public void TakeSeat(Seat seat)
        {

        }

        #region Temporary Methods
        private string GetNickname() => "AKapanadze"; // TOCHANGE (Must grab value from Database)

        private int GetTotalAmount() => new Random().Next(100, 10000); // TOCHANGE (Must grab value from Database)

        private List<PlayerOnTable> GetPlayerOnTables() => new List<PlayerOnTable>(); // TOCHANGE (Must grab value from Database)
        #endregion
    }
}
