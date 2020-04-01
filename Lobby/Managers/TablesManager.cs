using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using GameLogic.Table;
using Lobby.Communication;
using Lobby.Hubs;
using Lobby.Models;
using Lobby.Models.Game;
using Lobby.Models.Tournamnet;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Managers
{
    public class TableManager
    {
        public Dictionary<int, TableBase> Tables { get; private set; }

        public TableManager()
        {
            Tables = new Dictionary<int, TableBase>();
            CreateDefaultTables();
        }

        //TOCHANGE (Must get from Database)
        private void InitiateDefaultTables()
        {
            var cashTable = new CashTable(1, 
                "Minnesota I", 
                new NoLimitTexasHoldem(new Stakes(1, 2, 0.05), false, false), 
                6, 
                40, 
                100);
            AddTable(cashTable);

            cashTable = new CashTable(2, 
                "Charlotte I",
                new NoLimitTexasHoldem(new Stakes(1, 2, 0.05), false, false), 
                6, 
                40, 
                100);
            AddTable(cashTable);
            
        }

        private async Task StandFromSeat(PlayerOnTable playerOnTable, int tableId, bool isTournament = false)
        {
            if (playerOnTable.ConnectionId is null)
            {
                return;
            }
            
            await GameManager.HubContext.Groups.AddToGroupAsync(playerOnTable.ConnectionId,
                tableId + "spec");
            
            Console.WriteLine("is tournament: " + isTournament);

            await GameManager.HubContext.Clients.Client(playerOnTable.ConnectionId).SendAsync("OnStandUp",new
                OnStandUpModel()
                {
                    Success = true,
                    IsTournament = isTournament,
                });

        }

        private async Task NotifyTurn(PlayerOnTable playerOnTable)
        {
            var result = ResponseGenerator.GetPlayerActionNotificationModel(playerOnTable);
            if (playerOnTable.ConnectionId is null)
            {
                return;
            }
            
            await GameManager.HubContext.Clients.Client(playerOnTable.ConnectionId).SendAsync("YourTurn", result);
        }

        private async Task GameInitializedEventHandler(TableBase table)
        {
            await PokerHub.UpdateInfoForTable(table.Id);
        }

        public void CreateDefaultTables()
        {
            InitiateDefaultTables();
        }

        public void AddTable(TableBase table)
        {
            table.AddObserver(GameManager.AchievementManager);
            
            table.PlayTurnEventHandler += async (playerOnTable) => await NotifyTurn(playerOnTable);
            table.TableUpdateEvent += async () => await GameInitializedEventHandler(table);
            table.StandFromSeatEvent += async (playerOnTable, tableId, isTournament) => await StandFromSeat(playerOnTable, tableId, isTournament);
            
            Tables.Add(table.Id, table);
        }

        public void RemoveTable(int id)
        {
            Tables.Remove(id);
        }

        public List<TableBase> GetTableList()
        {
            return Tables.Values.Where(table => table is CashTable).ToList();
        }
        
    }
}
