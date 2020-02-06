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
                "Minnesota I", 
                new NoLimitTexasHoldem(new Stakes(1, 2), false, false), 
                6, 
                40, 
                100);
            Tables.Add(newTableId, cashTable);
            var table = cashTable;
            cashTable.GameInitializedEvent += async (sender, args) => await GameInitializedEventHandler(table);
            cashTable.PlayTurnEventHandler += async (playerOnTable) => await NotifyTurn(playerOnTable);
            cashTable.NextRoundEvent += async () => await GameInitializedEventHandler(table);
            cashTable.ZeroChipsEvent += async (playerOnTable) => await NotifyAboutReservation(playerOnTable);
            cashTable.StandFromSeatEvent += async (playerOnTable) => await StandFromSeat(playerOnTable);

            newTableId = 2;
            cashTable = new CashTable(newTableId, 
                "Charlotte I",
                new NoLimitTexasHoldem(new Stakes(1, 2), false, false), 
                6, 
                40, 
                100);
            Tables.Add(newTableId,cashTable);
            cashTable.GameInitializedEvent += async (sender, e) => await GameInitializedEventHandler(cashTable);
            cashTable.PlayTurnEventHandler += async (playerOnTable) => await NotifyTurn(playerOnTable);
            cashTable.NextRoundEvent += async () => await GameInitializedEventHandler(cashTable);
            cashTable.ZeroChipsEvent += async (playerOnTable) => await NotifyAboutReservation(playerOnTable);
            cashTable.StandFromSeatEvent += async (playerOnTable) => await StandFromSeat(playerOnTable);

                //CreateTable(6, 1, 2, 3);
        }

        private void CreateTable(int maxPlayers, int smallBlind, int bigBlind, int tableId)
        {
            var cashTable = new CashTable(tableId, 
                "Minnesota II", 
                new NoLimitTexasHoldem(new Stakes(smallBlind, bigBlind), false, false), 
                maxPlayers, 
                40, 
                100);
            Tables.Add(tableId, cashTable);
            cashTable.GameInitializedEvent += async (sender, args) => await GameInitializedEventHandler(cashTable);
            cashTable.PlayTurnEventHandler += async (playerOnTable) => await NotifyTurn(playerOnTable);
            cashTable.NextRoundEvent += async () => await GameInitializedEventHandler(cashTable);
            cashTable.ZeroChipsEvent += async (playerOnTable) => await NotifyAboutReservation(playerOnTable);
            cashTable.StandFromSeatEvent += async (playerOnTable) => await StandFromSeat(playerOnTable);
        }

        private async Task StandFromSeat(PlayerOnTable playerOnTable)
        {
            await GameManager.HubContext.Groups.AddToGroupAsync(playerOnTable.ConnectionId,
                playerOnTable.Seat.Table.Id + "spec");

            await GameManager.HubContext.Clients.Client(playerOnTable.ConnectionId).SendAsync("OnStandUp",new
            {
                Success = true,
            });

        }

        private async Task NotifyAboutReservation(PlayerOnTable playerOnTable)
        {
            Console.WriteLine(playerOnTable.ConnectionId);
            var table = playerOnTable.Seat.Table;
            var seat = playerOnTable.Seat;

            var player = playerOnTable.Player;

            await GameManager.HubContext.Groups.AddToGroupAsync(playerOnTable.ConnectionId, table.Id + "spec");
            
            
            await PokerHub.UpdateInfoForTable(table.Id);
            Console.WriteLine("info for table updated");

            var response = new ReserveSeatResponseModel()
            {
                SeatNumber = seat.Number,
            };

            await GameManager.HubContext.Clients.Client(playerOnTable.ConnectionId).SendAsync("ReserveSeatNotification",response);
            Console.WriteLine("return from invoke");
        }

        private async Task NotifyTurn(PlayerOnTable playerOnTable)
        {
            var result = ResponseGenerator.GetPlayerActionNotificationModel(playerOnTable);
            
            await GameManager.HubContext.Clients.Client(playerOnTable.ConnectionId).SendAsync("YourTurn", result);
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
