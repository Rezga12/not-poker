using System;
using System.Collections.Generic;
using System.Linq;
using GameLogic;
using Lobby.Communication;
using Lobby.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Managers
{
    public class TableManager
    {
        public Dictionary<int, CashTable> Tables { get; private set; }

        public TableManager()
        {
            Tables = new Dictionary<int, CashTable>();
            CreateDefaultTables();
        }

        //TOCHANGE (Must get from Database)
        private void InitiateDefaultTables()
        {
            int newTableId = 1;
            var cashTable = new CashTable(newTableId, 
                "Minnesota II", 
                new NoLimitTexasHoldem(new Stakes(5, 10), false, false), 
                6, 
                40, 
                100);
            Tables.Add(newTableId, cashTable);
            var table = cashTable;
            cashTable.GameInitializedEvent += (sender, args) => GameInitializedEventHandler(table.CurrentHand);

            newTableId = 2;
            cashTable = new CashTable(newTableId, 
                "Charlotte III",
                new NoLimitTexasHoldem(new Stakes(10, 20), false, false), 
                4, 
                40, 
                100);
            Tables.Add(newTableId,cashTable);
            cashTable.GameInitializedEvent += (sender, e) => GameInitializedEventHandler(cashTable.CurrentHand);
        }

        private void GameInitializedEventHandler(Hand hand)
        {
            var gameStartInfoModel = ResponseGenerator.GetGameStartInfoModel(hand);
            GameManager.HubContext.Clients.Group(hand.Table.Id.ToString()).SendAsync("GameStartInfo", gameStartInfoModel);
            GameManager.HubContext.Clients.Group(hand.Table.Id + "spec").SendAsync("GameStartInfo", gameStartInfoModel);
        }

        public void CreateDefaultTables()
        {
            InitiateDefaultTables();
        }

        public void AddTable(CashTable table)
        {
            Tables.Add(table.Id, table);
        }

        public void RemoveTable(int id)
        {
            Tables.Remove(id);
        }

        public List<CashTable> GetTableList()
        {
            return Tables.Values.ToList();
        }
    }
}
