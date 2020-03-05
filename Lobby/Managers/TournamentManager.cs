using System.Collections.Generic;
using System.Linq;
using GameLogic;
using GameLogic.Table;
using GameLogic.Tournament;
using GameLogic.Tournament.Config;
using GameLogic.Tournament.Engine;
using Lobby.Communication;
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
            tournament.TournamentConfig = TournamentConfigCreator.GetTournamentMethod();
            tournament.TableCreatedEvent += TournamentTableCreatedHandler;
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

        private void TournamentTableCreatedHandler(TournamentTable table, BaseTournament tournament)
        {
            GameManager.TableManager.AddTable(table);

            var tournamentMap = GameManager.CommunicationManager.ConnectedPlayersByTournament[tournament.Id];
            foreach (var entry in tournamentMap)
            {
                GameManager.HubContext.Clients.Client(entry.Key).SendAsync("TournamentInfoUpdate",
                    ResponseGenerator.GetTournamentInfo(tournament, entry.Value));
            }
        }
    }
}