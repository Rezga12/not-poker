using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameLogic.Achievement.Interfaces;
using GameLogic.Enums;

namespace GameLogic
{
    public class Player
    {
        public int Id { get; }

        public string Nickname { get; }

        public int TotalAmount { get; set; }

        public int Points { get; set; }

        public List<PlayerOnTable> PlayerOnTables { get; }
        
        public List<IAchievement> Achievements { get; }

        public Player(int id, string nickName, int totalAmount, List<PlayerOnTable> playerOnTables)
        {
            Id = id;
            Nickname = nickName;
            TotalAmount = totalAmount;
            Points = 100;
            PlayerOnTables = playerOnTables;
            
            Achievements = new List<IAchievement>();
        }

        public bool TakeSeat(Seat seat, int chipAmount)
        {
            var result = false;
            var playerOnTable = new PlayerOnTable(this, chipAmount, seat);
            
            if (seat.SitPlayer(playerOnTable))
            {
                PlayerOnTables.Add(playerOnTable);
                SubtractAmount(chipAmount);
                result = true;
            }

            return result;
        }

        private bool SubtractAmount(int amount)
        {
            bool result = false;

            if (TotalAmount >= amount)
            {
                TotalAmount -= amount;
                result = true;
            }

            return result;
        }

        public bool SitsOnTable(int tableId)
        {    
            Console.WriteLine("player list size: " + PlayerOnTables.Count);
            foreach (var playerOnTable in PlayerOnTables)
            {
                if (playerOnTable.Seat.Table.Id == tableId)
                {
                    return true;
                }
            }
            
            return false;
        }

        public void RemoveFromList(PlayerOnTable playerOnTable)
        {    
            
            for (int i=0;i<PlayerOnTables.Count;i++)
            {    
                Console.WriteLine("first Expression" + (PlayerOnTables[i].Seat.Table.Id == playerOnTable.Seat.Table.Id));
                Console.WriteLine("second Expression" + (PlayerOnTables[i].Seat.Number == playerOnTable.Seat.Number));
                if (PlayerOnTables[i].Seat.Table.Id == playerOnTable.Seat.Table.Id && PlayerOnTables[i].Seat.Number == playerOnTable.Seat.Number)
                {
                    PlayerOnTables.RemoveAt(i);
                    return;
                }
            }
        }

        public PlayerOnTable GetPlayerOnTable(int tableId)
        {
            PlayerOnTable result = null;
            
            foreach (var playerOnTable in PlayerOnTables)
            {
                if (playerOnTable.Seat.Table.Id == tableId)
                {
                    result = playerOnTable;
                    break;
                }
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
