using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using GameLogic.Models;
using Lobby.Communication;
using Lobby.Models;
using Lobby.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Hubs
{
    public class PokerHub : Hub
    {
        public async Task JoinTable(TableInfoRequestModel tableInfoRequest)
        {
            var table = GameManager.TableManager.Tables[tableInfoRequest.TableId];
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(tableInfoRequest.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            
            if (player.SitsOnTable(table.Id))
            {
                await  Groups.AddToGroupAsync(Context.ConnectionId, table.Id.ToString());
            }
            else
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, table.Id + "spec");
            }

            _ = UpdateInfoForTable(table.Id);
        }

        public async Task<LoginResponseModel> Login(LoginRequestModel loginRequest)
        {
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(loginRequest.SessionId);

            if (!GameManager.PlayerManager.HasPlayer(playerInfo.Id))
            {
                var player = new Player(playerInfo.Id, playerInfo.Name, 100_000, new List<PlayerOnTable>());
                GameManager.PlayerManager.AddPlayer(playerInfo.Id, player);
            }

            _ = Groups.AddToGroupAsync(Context.ConnectionId, "Lobby");

            return await Task.Run(() => new LoginResponseModel() {Success = true});
        }

        public async Task SitOnTable(SitResponseModel sitResponseModel)
        {
            var table = GameManager.TableManager.Tables[sitResponseModel.TableId];
            var seat = table.Seats[sitResponseModel.SeatNumber - 1];
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(sitResponseModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);

            if (seat.Reserver.Id == player.Id)
            {
                player.TakeSeat(seat, sitResponseModel.BuyInAmount);
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, table.Id + "spec");
                await Groups.AddToGroupAsync(Context.ConnectionId, table.Id.ToString());

                await UpdateInfoForTable(table.Id);
            }
            else
            {
                // TODO something went wrong
            }
        }

        public async Task<List<TableInfoModel>> GetTableInfoList()
        {
            return await Task.Run(() =>
                GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());
        }

        public async Task CancelReservation(CancelSitModel cancelSitModel)
        {
            var table = GameManager.TableManager.Tables[cancelSitModel.TableId];
            var seat = table.Seats[cancelSitModel.SeatId - 1];
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(cancelSitModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);

            if (seat.Reserver.Id == player.Id)
            {
                seat.ChangeStatus(SeatStatus.IsEmpty);
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, table.Id.ToString());
                await Groups.AddToGroupAsync(Context.ConnectionId, table.Id + "spec");

                await UpdateInfoForTable(table.Id);
                var playerOnTable = new PlayerOnTable(player, 0, seat);
                GameManager.CommunicationManager.RemoveConnection(Context.ConnectionId);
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
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(request.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);

            if (seat.ReserveSeat(player))
            {
                _ = UpdateInfoForTable(table.Id);
                var playerOnTable = new ConnectedPlayer()
                {
                    Player = player,
                    Seat = seat,
                };
                
                GameManager.CommunicationManager.AddConnection(Context.ConnectionId, playerOnTable);
            }
            else
            {
                // TODO something went wrong
            }

            var response = new ReserveSeatResponseModel()
            {
                SeatNumber = request.Number
            };

            return await Task.Run(() => response);
        }

        private async Task UpdateInfoForTable(int tableId)
        {
            var table = GameManager.TableManager.Tables[tableId];

            var result = ResponseGenerator.GetTableInfoModel(table);
            await Clients.Group(table.Id + "spec").SendAsync("TableInfoUpdate", result);
            result.IsSitting = true;
            await Clients.Group(table.Id.ToString()).SendAsync("TableInfoUpdate", result);

            await Clients.Groups("Lobby").SendAsync("TableListUpdate",
                GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            var connectionId = Context.ConnectionId;

            if (GameManager.CommunicationManager.Connections.TryGetValue(connectionId, out var playerOnTable))
            {
                GameManager.CommunicationManager.RemoveConnection(connectionId);
                
                if (playerOnTable.Seat != null)
                {
                    if (playerOnTable.Seat.Status == SeatStatus.IsReserved)
                    {
                        playerOnTable.Seat.ChangeStatus(SeatStatus.IsEmpty);
                    }
                }

                return Task.Run(() => UpdateInfoForTable(playerOnTable.Seat.Table.Id));
            }

            return Task.Run(() => { });
        }
    }
}