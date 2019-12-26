using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using Lobby.Communication;
using Lobby.Hubs;
using Lobby.Models;
using Lobby.Models.Game;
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
            cashTable.GameInitializedEvent += async (sender, args) => await GameInitializedEventHandler(table);
            cashTable.PlayTurnEventHandler += async (playerOnTable) => await NotifyTurn(playerOnTable);
            cashTable.NextRoundEvent += async () => await GameInitializedEventHandler(table);

            newTableId = 2;
            cashTable = new CashTable(newTableId, 
                "Charlotte III",
                new NoLimitTexasHoldem(new Stakes(10, 20), false, false), 
                4, 
                40, 
                100);
            Tables.Add(newTableId,cashTable);
            cashTable.GameInitializedEvent += async (sender, e) => await GameInitializedEventHandler(cashTable);
            cashTable.PlayTurnEventHandler += async (playerOnTable) => await NotifyTurn(playerOnTable);
            cashTable.NextRoundEvent += async () => await GameInitializedEventHandler(cashTable);
        }

        private async Task NotifyTurn(PlayerOnTable playerOnTable)
        {
            var result = ResponseGenerator.GetPlayerActionNotificationModel(playerOnTable);
            
            await GameManager.HubContext.Clients.Client(playerOnTable.ConnectionId).SendAsync("YourTurn", result);
        }

        private void f(int tableId)
        {
            Console.WriteLine(tableId);
        }

        private async Task GameInitializedEventHandler(CashTable table)
        {
            await PokerHub.UpdateInfoForTable(table.Id);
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
