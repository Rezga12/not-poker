using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using Lobby.Communication;
using Lobby.Models;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Hubs
{
    public class PokerHub : Hub
    {
        public async Task<TableInfoModel> GetTableInfo(string id)
        {
            var table = GameManager.TableManager.Tables[id];
            return await Task.Run(() => ResponseGenerator.GetTableInfoModel(table));
            
        }

        public async Task<List<TableInfoModel>> GetTableInfoList()
        {
            return await Task.Run(() => GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());
        }


        private TableInfoModel GetDummyTableInfo()
        {
            return new TableInfoModel()
            {
                Name = "Good Table",
                Seats = new []
                {
                    new SeatInfoModel()
                    {
                        Status = SeatStatus.IsEmpty
                    },
                    new SeatInfoModel()
                    {
                        Status = SeatStatus.IsEmpty
                    },
                    new SeatInfoModel()
                    {
                        Status = SeatStatus.IsEmpty
                    },
                    new SeatInfoModel()
                    {
                        Status = SeatStatus.IsEmpty,
                        Player = new PlayerInfoModel()
                        {
                            Name = "Revazi"
                        }
                    },
                    new SeatInfoModel()
                    {
                        Status = SeatStatus.IsEmpty
                    },
                    new SeatInfoModel()
                    {
                        Status = SeatStatus.IsEmpty
                    },
                }
            };
        }
    }
}