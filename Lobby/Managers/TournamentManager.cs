using System.Collections.Generic;
using System.Linq;
using GameLogic.Tournament;

namespace Lobby.Managers
{
    public class TournamentManager
    {
        private Dictionary<long, BaseTournament> Tournaments { get; set; }
        public TournamentManager()
        {
            Tournaments = new Dictionary<long, BaseTournament>();
            
            var tournament = new BaseTournament()
            {
                Name = "Test Tourney",
                Id = 1,
            };

            AddTournament(tournament);
        }

        public List<BaseTournament> GetTournamentList()
        {
            return Tournaments.Values.ToList();
        }

        public void AddTournament(BaseTournament tournament)
        {
            Tournaments.Add(tournament.Id, tournament);
        }

        public BaseTournament GetTournament(long tournamentId)
        {
            return Tournaments.TryGetValue(tournamentId, out var tournament) ? tournament : null;
        }
    }
}