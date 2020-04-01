using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using GameLogic.Table;
using Lobby.Communication;
using Lobby.Managers;
using Lobby.Models;
using Lobby.Models.Achievements;
using Lobby.Models.Game;
using Lobby.Models.Shop;
using Lobby.Models.Table;
using Lobby.Models.Tournament.Register;
using Lobby.Models.Tournament.Unregister;
using Lobby.Models.Tournamnet;
using Lobby.Repositories;
using Lobby.Repositories.Implementations;
using Lobby.Repositories.Interfaces;
using Lobby.Repositories.Models;
using Microsoft.AspNetCore.SignalR;
using Timer = System.Timers.Timer;

namespace Lobby.Hubs
{
    public class PokerHub : Hub
    {
        public async Task<TableInfoModel> JoinTable(TableInfoRequestModel tableInfoRequest)
        { 
            var table = GameManager.TableManager.Tables[tableInfoRequest.TableId];
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(tableInfoRequest.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            var isSitting = player.SitsOnTable(table.Id);
            if (isSitting)
            {
                var seat = table.GetPlayerSeatById(player.Id);
                seat.PlayerOnTable.ConnectionId = Context.ConnectionId;
                seat.PlayerOnTable.Disconnected = false;
                seat.PlayerOnTable.LeaveTableNextHand = false;
                seat.PlayerOnTable.SitOutNextHand = false;
                
                var connectedPlayer = new ConnectedPlayer()
                {
                    Player = player,
                    Seat = seat,
                };
                
                GameManager.CommunicationManager.AddConnection(Context.ConnectionId, connectedPlayer);
                
                await  Groups.AddToGroupAsync(Context.ConnectionId, table.Id.ToString());
            }
            else
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, table.Id + "spec");
            }

            if (table.CurrentHand?.PlayerToAct != null && table.CurrentHand.PlayerToAct.Player.Id == playerInfo.Id)
            {
                var result = ResponseGenerator.GetPlayerActionNotificationModel(table.CurrentHand.PlayerToAct);
                await Clients.Client(Context.ConnectionId).SendAsync("YourTurn", result);
            }
            
            var response = ResponseGenerator.GetTableInfoModel(table, playerInfo.Id);
            response.IsSitting = isSitting;

            await Groups.AddToGroupAsync(Context.ConnectionId, "user" + player.Id);
            
            return response;
        }

        public LoginResponseModel Login(LoginRequestModel loginRequest)
        {
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(loginRequest.SessionId);

            if (playerInfo is null)
            {
                RepositoryManager.PlayerRepository.SavePlayerSession(loginRequest.SessionId, loginRequest.SessionId);
            }
            
            playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(loginRequest.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            
            if (player is null)
            {
                player = new Player(playerInfo.Id, playerInfo.Name, 100_000, new List<PlayerOnTable>());
                player.Achievements.AddRange(GameManager.AchievementManager.GetAvailableAchievements());
                GameManager.PlayerManager.AddPlayer(playerInfo.Id, player);
            }

            _ = Groups.AddToGroupAsync(Context.ConnectionId, "Lobby");
            GameManager.CommunicationManager.AddConnectionToPokerRoom(playerInfo.Id, Context.ConnectionId);
            
            var result = new LoginResponseModel()
            {
                Points = player.Points,
                Success = true,
                Username = player.Nickname,
            };

            return result;
        }

        public async Task<SitTableResponseModel> SitOnTable(SitResponseModel sitResponseModel)
        {
            var table = GameManager.TableManager.Tables[sitResponseModel.TableId];
            var seat = table.Seats[sitResponseModel.SeatNumber - 1];
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(sitResponseModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);

            var result = new SitTableResponseModel()
            {
                Success = false
            };

            if (player.SitsOnTable(table.Id))
            {
                Console.WriteLine(player.PlayerOnTables.Count);
                return result;
            }

            if (player.TakeSeat(seat, sitResponseModel.BuyInAmount))
            {
                seat.PlayerOnTable.ConnectionId = Context.ConnectionId;
                
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, table.Id + "spec");
                await Groups.AddToGroupAsync(Context.ConnectionId, table.Id.ToString());
                await UpdateInfoForTable(table.Id);
            }
            else
            {
                return result;
            }

            result.Success = true;
            return result;
        }

        public async Task<List<TableInfoModel>> GetTableInfoList()
        {

            return await Task.Run(() => 
                GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());
        }

        public async Task CancelReservation(CancelSitModel cancelSitModel)
        {    
            Console.WriteLine("CancelReservation");
            var table = GameManager.TableManager.Tables[cancelSitModel.TableId];
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(cancelSitModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);

            Seat seat = null;
            
            foreach (var st in table.Seats)
            {
                if (st.Reserver != null && st.Reserver.Id == player.Id)
                {
                    seat = st;
                }
            }

            if (seat is null)
            {
                return;
            }

            if (seat.Reserver.Id == player.Id)
            {
                seat.ChangeState(SeatState.IsEmpty);
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, table.Id.ToString());
                await Groups.AddToGroupAsync(Context.ConnectionId, table.Id + "spec");
                await UpdateInfoForTable(table.Id);                
                GameManager.CommunicationManager.RemoveConnection(Context.ConnectionId);
            }
            else
            {
                // TODO something went wrong
            }
        }

        public async Task<ReserveSeatResponseModel> ReserveSeat(SitTableInfoModel request)
        {    
            Console.WriteLine("sessionId: " + request.SessionId);
            
            var table = GameManager.TableManager.Tables[request.TableId];
            var seat = table.Seats[request.Number - 1];
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(request.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            
            var response = new ReserveSeatResponseModel()
            {
                SeatNumber = request.Number,
                Success = true,
            };
            
            if (player.SitsOnTable(table.Id))
            {
                Console.WriteLine("Sits On Table");
                response.Success = false;
                return await Task.Run(() => response);
            }

            if (seat.ReserveSeat(player))
            {
                _ = UpdateInfoForTable(table.Id);
                var playerOnTable = new ConnectedPlayer()
                {
                    Player = player,
                    Seat = seat,
                };
                
                GameManager.CommunicationManager.AddConnection(Context.ConnectionId, playerOnTable);
                
                Console.WriteLine(Context.ConnectionId);
            }
            else
            {
                // TODO something went wrong
            } 
            
            return await Task.Run(() => response);
        }

        public static async Task UpdateInfoForTable(int tableId)
        {
            var table = GameManager.TableManager.Tables[tableId];
            var resultForSpectators = ResponseGenerator.GetTableInfoModel(table);
            await GameManager.HubContext.Clients.Group(table.Id + "spec").SendAsync("TableInfoUpdate", resultForSpectators);

            foreach (var seat in table.Seats)
            {
                if (seat.PlayerOnTable == null || seat.PlayerOnTable.ConnectionId is null) continue;
                
                var tableInfoForPlayer =
                    ResponseGenerator.GetTableInfoModel(table, seat.PlayerOnTable.Player.Id);
                tableInfoForPlayer.IsSitting = true;

                await GameManager.HubContext.Clients.Client(seat.PlayerOnTable.ConnectionId)
                    .SendAsync("TableInfoUpdate", tableInfoForPlayer);
            }

            await GameManager.HubContext.Clients.Groups("Lobby").SendAsync("TableListUpdate",
                GameManager.TableManager.GetTableList().Select(ResponseGenerator.GetTableInfoModel).ToList());
        }

        public void PlayerAction(PlayerActionResponseModel playerActionResult)
        {
            var canGetTable = GameManager.TableManager.Tables.TryGetValue(playerActionResult.TableId, out var table);
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(playerActionResult.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            var playerOnTable = player.GetPlayerOnTable(playerActionResult.TableId);

            playerOnTable.StopTurnTimer();

            switch (playerActionResult.ActionType)
            {
                case ActionType.Call:
                    playerOnTable.Call();
                    break;
                case ActionType.Check:
                    playerOnTable.Check();
                    break;
                case ActionType.Raise:
                    playerOnTable.Raise(playerActionResult.Amount);
                    break;
                case ActionType.Bet:
                    playerOnTable.Bet(playerActionResult.Amount);
                    break;
                case ActionType.Fold:
                    playerOnTable.Fold();
                    break;
                case ActionType.Muck:
                    break;
                case ActionType.ShowCards:
                    playerOnTable.OpenCards();
                    break;
                default:
                    break;
            }

            if (canGetTable)
            {
                table.CurrentHand.ContinueGame();
                table.InvokeTableUpdateHandler();
            }
        }

        public async Task SittingStateChange(SittingStateChangeModel sittingStateChangeModel)
        {    
            Console.WriteLine(sittingStateChangeModel.SittingOut);
            
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(sittingStateChangeModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            var playerOnTable = player.GetPlayerOnTable(sittingStateChangeModel.TableId);

            if (playerOnTable is null)
            {
                return;
            }

            if (sittingStateChangeModel.NextBigBlind)
            {
                Console.WriteLine("sit out net big blind: " + sittingStateChangeModel.SittingOut);
                playerOnTable.SitOutNextBigBlind(sittingStateChangeModel.SittingOut);
            }
            else
            {
                if (sittingStateChangeModel.SittingOut)
                {
                    playerOnTable.SitOut();
                }
                else
                {
                    playerOnTable.SitIn();
                }
            }

            await UpdateInfoForTable(sittingStateChangeModel.TableId);
        }

        public async Task LeaveTable(LeaveTableModel leaveTableModel)
        {    
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(leaveTableModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            var playerOnTable = player.GetPlayerOnTable(leaveTableModel.TableId);

            if (playerOnTable is null)
            {
                return;
            }
            
            playerOnTable.LeaveTableNextHand = true;
            if (playerOnTable.Seat.Table.TableState == TableState.WaitingGame)
            {
                playerOnTable.Seat.EmptySeat();
                await Groups.AddToGroupAsync(Context.ConnectionId, playerOnTable.Seat.Table.Id + "spec");
                await UpdateInfoForTable(playerOnTable.Seat.Table.Id);
                
                Console.WriteLine("player on tables count: " + player.PlayerOnTables.Count);
            }

            Console.WriteLine("leave Table");
        }

        public List<TournamentInfoModel> GetTournamentList()
        {
            // Console.WriteLine(ThreadPool.GetMaxThreads(out int maxThreads, out int completionPortTreads));
            return GameManager.TournamentManager.GetTournamentList().Select(ResponseGenerator.GetTournamentInfo).ToList();
        }

        public async Task<TournamentInfoModel> JoinTournamentLobby(TournamentInfoRequestModel requestModel)
        {
            var resultTournament = GameManager.TournamentManager.GetTournament(requestModel.TournamentId);
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.Username);
            
            if (resultTournament is null)
            {
                // TODO send some exception or smth
                return new TournamentInfoModel();
            }
            
            GameManager.CommunicationManager.AddTournamentConnection(requestModel.TournamentId, playerInfo.Id, Context.ConnectionId);
            await Groups.AddToGroupAsync(Context.ConnectionId, $"tournament{requestModel.TournamentId}");
            await Groups.AddToGroupAsync(Context.ConnectionId, "user" + playerInfo.Id);

            return ResponseGenerator.GetTournamentInfo(resultTournament, playerInfo.Id);
        }

        public async Task<RegisterResponseModel> TournamentRegister(RegisterRequestModel requestModel)
        {
            var tournament = GameManager.TournamentManager.GetTournament(requestModel.TournamentId);
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.Username);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            
            var response = new RegisterResponseModel();

            if (tournament is null || player is null || !tournament.RegisterPlayer(player))
            {
                return response;
            }

            await UpdateTournamentList(requestModel.TournamentId);
            
            response.Success = true;
            return response;
        }

        public async Task<RegisterResponseModel> TournamentReEnter(RegisterRequestModel requestModel)
        {
            var tournament = GameManager.TournamentManager.GetTournament(requestModel.TournamentId);
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.Username);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            
            var response = new RegisterResponseModel();
            if (tournament is null || player is null || !tournament.ReEnter(player))
            {
                return response;
            }
            
            await UpdateTournamentList(requestModel.TournamentId);
            
            response.Success = true;
            return response;
        }

        public async Task<UnregisterResponseModel> TournamentUnregister(UnregisterRequestModel requestModel)
        {
            var tournament = GameManager.TournamentManager.GetTournament(requestModel.TournamentId);
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.Username);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            
            var response = new UnregisterResponseModel();
            
            if (tournament is null || player is null || !tournament.UnregisterPlayer(player.Id))
            {
                return response;
            }

            await UpdateTournamentList(requestModel.TournamentId);
            
            response.Success = true;
            return response;
        }

        public static async Task UpdateTournamentList(long tournamentId)
        {
            var tournament = GameManager.TournamentManager.GetTournament(tournamentId);
            var tournamentMap = GameManager.CommunicationManager.ConnectedPlayersByTournament[tournament.Id];
            foreach (var key in tournamentMap.Keys)
            {
                var success = tournamentMap.TryGetValue(key, out var connectionId);
                if (success)
                {
                    await GameManager.HubContext.Clients.Client(key).SendAsync("TournamentInfoUpdate",
                        ResponseGenerator.GetTournamentInfo(tournament, tournamentMap[key]));
                }
            }
        }

        public async Task<BasicResponseModel> AddOn(CancelSitModel requestModel)
        {
            var canGetTable = GameManager.TableManager.Tables.TryGetValue(requestModel.TableId, out var table);
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.SessionId);
            
            var result = new BasicResponseModel();

            if (!canGetTable || playerInfo is null)
            {
                return result;
            }

            var tournament = ( (TournamentTable)table).Tournament;

            if (!tournament.AddOn(playerInfo.Id))
            {
                Console.WriteLine("AddOn failed 2");
                return result;
            }
            
            result.Success = true;
            var canGetPlayer = tournament.RegisteredPlayers.TryGetValue(playerInfo.Id, out var playerOnTable);
            if (!canGetPlayer)
            {
                Console.WriteLine("AddOn failed 3");
                return result;
            }
            
            await UpdateInfoForTable(playerOnTable.Seat.Table.Id);

            return result;
        }

        public async Task<BasicResponseModel> ReBuy(RebuyRequestModel requestModel)
        {
            Console.WriteLine("tableid: " + requestModel.TableId);
            Console.WriteLine("userid: " + requestModel.SessionId);
            var canGetTable = GameManager.TableManager.Tables.TryGetValue(requestModel.TableId, out var table);
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.SessionId);
            
            var result = new BasicResponseModel();
            var a = table ! is TournamentTable;

            if (!canGetTable || playerInfo is null )
            {
                
                return result;
            }
            
            
            var tournament = ( (TournamentTable)table).Tournament;

            if (requestModel.ReBuy)
            {
                result.Success = tournament.ReBuy(playerInfo.Id);
            }
            else
            {
                result.Success = tournament.ReBuyCancelled(playerInfo.Id);
            }

            await UpdateInfoForTable(table.Id);

            return result;
        }

        public List<AchievementInfoModel> GetAchievements(BasicRequestModel requestModel)
        {
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);

            return player.Achievements.Select(ResponseGenerator.GetAchievementInfoModel).ToList();
        }

        public ShopInfoModel GetShopItems(BasicRequestModel requestModel)
        {
            IShopRepository repo = new ShopRepositoryMock();
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(requestModel.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);

            return new ShopInfoModel()
            {
                Points = player.Points,
                ShopItems = repo.GetShopItems(),
            };
        }

        public BuyResponseModel BuyShopItem(ShopPurchaseRequest request)
        {
            IShopRepository repo = new ShopRepositoryMock();
            var playerInfo = RepositoryManager.PlayerRepository.GetPlayerInfoBySessionId(request.SessionId);
            var player = GameManager.PlayerManager.GetPlayer(playerInfo.Id);
            
            var result = new BuyResponseModel();

            if (!repo.ContainsItem(request.ItemId))
            {
                return result;
            }
            
            var item = repo.GetItem(request.ItemId);
            
            if (item.Price > player.Points)
            {
                return result;
            }

            player.Points -= item.Price;
            result.NewBalance = player.Points;
            result.Success = true;

            return result;
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            Console.WriteLine("on diconected async");
            var connectionId = Context.ConnectionId;
            var contains =
                GameManager.CommunicationManager.Connections.TryGetValue(connectionId, out var connectedPlayer);
            GameManager.CommunicationManager.RemoveConnection(Context.ConnectionId);
            
            if (GameManager.CommunicationManager.ConnectionIdPerTournamentLobby.ContainsKey(connectionId))
            {
                Console.WriteLine("removeing connection lobby");
                GameManager.CommunicationManager.RemoveTournamentConnection(connectionId);
            }
            else if (GameManager.CommunicationManager.PokerRoomConnectionsReverse.ContainsKey(Context.ConnectionId))
            {
                var playerId = GameManager.CommunicationManager.PokerRoomConnectionsReverse[connectionId];
                GameManager.CommunicationManager.RemoveConnectionFromPokerRoom(Context.ConnectionId);
                Clients.Group("user" + playerId).SendAsync("DisconnectedFromPokerRoom");
            }
            
            if (contains)
            {
                if (connectedPlayer.Seat.Status == SeatState.IsReserved)
                {
                    connectedPlayer.Seat.ChangeState(SeatState.IsEmpty);
                }
                else if (connectedPlayer.Seat.Table.TableState == TableState.WaitingGame)
                {
                    connectedPlayer.Seat.EmptySeat();
                }
                else
                { 
                    if (connectedPlayer.Seat.PlayerOnTable != null)
                    {
                        connectedPlayer.Seat.PlayerOnTable.SitOutNextHand = true;
                        connectedPlayer.Seat.PlayerOnTable.ConnectionId = "";
                        connectedPlayer.Seat.PlayerOnTable.Disconnected = true;
                    }
                }

                return Task.Run(() => UpdateInfoForTable(connectedPlayer.Seat.Table.Id));
            }
            

            return Task.Run(() => { });
        }
    }
}