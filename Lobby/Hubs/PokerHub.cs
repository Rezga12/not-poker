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
using Lobby.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Hubs
{
    public class PokerHub : Hub
    {
        public async Task<TableInfoModel> GetTableInfo(TableInfoRequestModel tableInfoRequest)
        {
            var table = GameManager.TableManager.Tables[tableInfoRequest.TableId];    
            return await Task.Run(() => ResponseGenerator.GetTableInfoModel(table));
        }

        public async Task<LoginResponseModel> Login(LoginRequestModel loginRequest)
        {
            int playerId = RepositoryManager.PlayerRepository.GetPlayerIdBySession(loginRequest.SessionId);
            
            if (!GameManager.PlayerManager.HasPlayer(playerId))
            {
                var player = new Player(playerId, loginRequest.SessionId,100000, new List<PlayerOnTable>());
                GameManager.PlayerManager.AddPlayer(playerId, player);
            }

            return await Task.Run(() => new LoginResponseModel(){Success = true});
        }

        public async Task SitOnTable(SitResponseModel sitResponseModel)
        {
            var table = GameManager.TableManager.Tables[sitResponseModel.TableId];
            var seat = table.Seats[sitResponseModel.SeatNumber - 1];
            var playerId = RepositoryManager.PlayerRepository.GetPlayerIdBySession(sitResponseModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerId);
            
            if (seat.Reserver.Id == player.Id)
            {
                player.TakeSeat(seat, sitResponseModel.BuyInAmount);
                await Clients.All.SendAsync("TableInfoUpdate", ResponseGenerator.GetTableInfoModel(table));
            }
            else
            {
                // TODO something went wrong
            }
        }
        
        public async Task<List<TableInfoModel>> GetTableInfoList()
        {
            return await Task.Run(() => GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());
        }

        public async Task CancelReservation(CancelSitModel cancelSitModel)
        {    
            var table = GameManager.TableManager.Tables[cancelSitModel.TableId];
            var seat = table.Seats[cancelSitModel.SeatId - 1];
            var playerId = RepositoryManager.PlayerRepository.GetPlayerIdBySession(cancelSitModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerId);

            if (seat.Reserver.Id == player.Id)
            {
                seat.ChangeStatus(SeatStatus.IsEmpty);
                await Clients.All.SendAsync("TableInfoUpdate", ResponseGenerator.GetTableInfoModel(table));
            }
            else
            {
                // TODO something went wrong
            }
        }

        public async Task<ReserveSeatResponseModel> ReserveSeat(SitTableInfoModel request)
        {
            var table = GameManager.TableManager.Tables[request.TableId];
            var seat = table.Seats[request.Number - 1];
            var playerId = RepositoryManager.PlayerRepository.GetPlayerIdBySession(request.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerId);

            if (seat.ReserveSeat(player))
            {
                await Clients.All.SendAsync("TableInfoUpdate", ResponseGenerator.GetTableInfoModel(table));
            }
            else
            {
                // TODO something went wrong
            }
            
            var response = new ReserveSeatResponseModel()
            {
                SeatNumber = request.Number
            };
            
            return await Task.Run(() =>  response);
        }
    }
}