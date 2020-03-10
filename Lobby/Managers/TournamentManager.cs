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

            var tournament = new SitAndGoTournament(1, new NoLimitTexasHoldem(new Stakes(10,20,0), false, false));
            tournament.TableCreatedEvent += TournamentTableCreatedHandler;
            tournament.TournamentLobbyUpdateEvent += TournamentLobbyUpdateHandler;
            tournament.TournamentStartedEvent += TournamentStartEvent;
            
            AddTournament(tournament);
        }

        public List<BaseTournament> GetTournamentList()
        {
            return Tournaments.Values.ToList();
        }

        public void AddTournament(BaseTournament tournament)
        {
            Tournaments.Add(tournament.Id, tournament);
            GameManager.CommunicationManager.AddTournament(tournament.Id);
        }

        public BaseTournament GetTournament(long tournamentId)
        {
            return Tournaments.TryGetValue(tournamentId, out var tournament) ? tournament : null;
        }

        private async Task TournamentTableCreatedHandler(TournamentTable table, BaseTournament tournament)
        {
            GameManager.TableManager.AddTable(table);
            await PokerHub.UpdateTournamentList(tournament.Id);
        }

        private async Task TournamentLobbyUpdateHandler(BaseTournament tournament)
        {
            await PokerHub.UpdateTournamentList(tournament.Id);
        }

        private async Task TournamentStartEvent(BaseTournament tournament)
        {
            var connectionDictionary = GameManager.CommunicationManager.ConnectedPlayersByTournament[tournament.Id];
            foreach (var pair in connectionDictionary)
            {
                var playerOnTable = tournament.RegisteredPlayers[pair.Value];
                var tournamentStartModel = new TournamentStartModel()
                {
                    TableId = playerOnTable.Seat.Table.Id,
                    TournamentId = tournament.Id,
                };

                await GameManager.HubContext.Clients.Client(pair.Key)
                    .SendAsync("TournamentStart", tournamentStartModel);
            }
        }
    }
}