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

            newTableId = 2;
            cashTable = new CashTable(newTableId, 
                "Charlotte III",
                new NoLimitTexasHoldem(new Stakes(10, 20), false, false), 
                4, 
                40, 
                100);
            Tables.Add(newTableId,cashTable);
            cashTable.GameInitializedEvent += async (sender, e) => await GameInitializedEventHandler(cashTable);
        }

        private async Task GameInitializedEventHandler(CashTable table)
        {
            var result = ResponseGenerator.GetTableInfoModel(table);

            await  GameManager.HubContext.Clients.Group(table.Id + "spec").SendAsync("TableInfoUpdate", result);
            result.IsSitting = true;
            _ = GameManager.HubContext.Clients.Group(table.Id.ToString()).SendAsync("TableInfoUpdate", result);

            _ = GameManager.HubContext.Clients.Groups("Lobby").SendAsync("TableListUpdate",
                GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());

            var holeCardsModels = ResponseGenerator.GetHiddenDeliveredCards(table);
            Console.WriteLine(holeCardsModels.Count);
            _ = GameManager.HubContext.Clients.Groups(table.Id + "spec").SendAsync("HoleCardsDelivered", holeCardsModels);

            foreach (var holeCardModel in holeCardsModels)
            {
                var realHoleCards = table.Seats[holeCardModel.SeatNumber - 1].PlayerOnTable.HoleCards;
                var connectionId = table.Seats[holeCardModel.SeatNumber - 1].PlayerOnTable.ConnectionId;

                for (int i = 0; i < realHoleCards.Count; i++)
                {
                    holeCardModel.Cards[i].Rank = realHoleCards[i].Rank;
                    holeCardModel.Cards[i].Suit = realHoleCards[i].Suit;
                }

                _ = GameManager.HubContext.Clients.Client(connectionId).SendAsync("HoleCardsDelivered", holeCardsModels);
                
                for (int i = 0; i < realHoleCards.Count; i++)
                {
                    holeCardModel.Cards[i].Rank = Rank.None;
                    holeCardModel.Cards[i].Suit = Suit.None;
                }
            }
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
