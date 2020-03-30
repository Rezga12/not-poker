using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Table;
using GameLogic.Tournament;
using GameLogic.Tournament.Config;
using GameLogic.Tournament.Engine;
using Lobby.Communication;
using Lobby.Hubs;
using Lobby.Models.Tournamnet;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Managers
{
    public class TournamentManager
    {
        private Dictionary<long, BaseTournament> Tournaments { get; set; }
        
        public TournamentManager()
        {
            Tournaments = new Dictionary<long, BaseTournament>();

            var tournament = new SitAndGoTournament(1, 
                new NoLimitTexasHoldem(new Stakes(10,20,0), false, false),
                "C:/Users/rezga/Desktop/not-poker/Lobby/tournamentConfig.json");
            tournament.TableCreatedEvent += TournamentTableCreatedHandler;
            tournament.TournamentLobbyUpdateEvent += TournamentLobbyUpdateHandler;
            tournament.TournamentStartedEvent += TournamentStartEventHandler;
            tournament.PlayerReassignedEvent += PlayerReassignedHandler;
            
            var tournament2 = new ScheduledTournament(2, new NoLimitTexasHoldem(new Stakes(10, 20, 0), false, false),
                "C:/Users/rezga/Desktop/not-poker/Lobby/scheduledTournamentConfig.json");
            tournament2.TableCreatedEvent += TournamentTableCreatedHandler;
            tournament2.TournamentLobbyUpdateEvent += TournamentLobbyUpdateHandler;
            tournament2.TournamentStartedEvent += TournamentStartEventHandler;
            tournament2.PlayerReassignedEvent += PlayerReassignedHandler;
            
            AddTournament(tournament);
            AddTournament(tournament2);
        }

        private void PlayerReassignedHandler(BaseTournament tournament, PlayerOnTable playerOnTable)
        {
            var connectionId = GameManager.CommunicationManager.ConnectedPlayersByTournamentReverse[tournament.Id][playerOnTable.Player.Id];
            var model = new PlayerReassignedModel()
            {
                TableId = playerOnTable.Seat.Table.Id,
            };
            
            GameManager.HubContext.Clients.Client(connectionId).SendAsync("PlayerReassigned", model);
        }

        public List<BaseTournament> GetTournamentList()
        {
            return Tournaments.Values.ToList();
        }

        public void AddTournament(BaseTournament tournament)
        {
            Tournaments.Add(tournament.Id, tournament);
            GameManager.CommunicationManager.AddTournament(tournament.Id);
            tournament.Start();
        }

        public BaseTournament GetTournament(long tournamentId)
        {
            return Tournaments.TryGetValue(tournamentId, out var tournament) ? tournament : null;
        }

        private void TournamentTableCreatedHandler(TournamentTable table, BaseTournament tournament)
        {
            GameManager.TableManager.AddTable(table);
        }

        private async Task TournamentLobbyUpdateHandler(BaseTournament tournament)
        {
            await PokerHub.UpdateTournamentList(tournament.Id);
        }

        private async Task TournamentStartEventHandler(BaseTournament tournament)
        {
            foreach (var playerId in tournament.RegisteredPlayers.Keys)
            {
                if (GameManager.CommunicationManager.ConnectedPlayersByTournamentReverse[tournament.Id].ContainsKey(playerId))
                {
                    var tournamentStartModel = new TournamentStartModel()
                    {
                        TournamentId = tournament.Id,
                        TableId = tournament.RegisteredPlayers[playerId].Seat.Table.Id,
                    };
                    
                    
                    var tournamentLobbyConnectionId = GameManager.CommunicationManager.ConnectedPlayersByTournamentReverse[tournament.Id][playerId];
                    await GameManager.HubContext.Clients.Client(tournamentLobbyConnectionId)
                        .SendAsync("TournamentStart", tournamentStartModel);
                    
                }else if (GameManager.CommunicationManager.PokerRoomConnections.ContainsKey(playerId))
                {
                    var tournamentStartModel = new TournamentStartModel()
                    {
                        TournamentId = tournament.Id,
                        TableId = tournament.RegisteredPlayers[playerId].Seat.Table.Id,
                    };
                    
                    var pokerRoomConnectionId = GameManager.CommunicationManager.PokerRoomConnections[playerId];
                    await GameManager.HubContext.Clients.Client(pokerRoomConnectionId)
                        .SendAsync("TournamentStart", tournamentStartModel);
                }
            }
        }
    }
}