using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
            //Clients.Group()

            var table = GameManager.TableManager.Tables[id];    
            return await Task.Run(() => ResponseGenerator.GetTableInfoModel(table));
            
        }

        public async Task SitOnTable(SitResponseModel sitResponseModel)
        {
            var table = GameManager.TableManager.Tables[sitResponseModel.TableId];
            var seat = table.Seats[sitResponseModel.SeatNumber - 1];
            
            if (sitResponseModel.Result)
            {    
                //seat.TrySitPlayer();
            }
            else
            {
                seat.ChangeStatus(SeatStatus.IsEmpty);
                
                await Clients.All.SendAsync("TableInfoUpdate", ResponseGenerator.GetTableInfoModel(table));
            }
        }
        

        public async Task<List<TableInfoModel>> GetTableInfoList()
        {
            return await Task.Run(() => GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());
        }

        public async Task<ReserveSeatResponseModel> ReserveSeat(SitTableInfoModel request)
        {
            var table = GameManager.TableManager.Tables[request.TableId];
            var seat = table.Seats[request.Number - 1];

            if (seat.ReserveSeat())
            {
                await Clients.All.SendAsync("TableInfoUpdate", ResponseGenerator.GetTableInfoModel(table));
            }
            else
            {
                
            }
            var response = new ReserveSeatResponseModel()
            {
                SeatNumber = request.Number
            };
            
            return await Task.Run(() =>  response);
        }


    }
}