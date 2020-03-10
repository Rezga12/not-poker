using System.Collections.Generic;
using Lobby.Models;

namespace Lobby.Managers
{
    public class CommunicationManager
    {
        public Dictionary<string,ConnectedPlayer> Connections { get; set; }
        public Dictionary<long, Dictionary<string, int>> ConnectedPlayersByTournament { get; set; }
        private Dictionary<string, long> ConnectionIdPerTournament { get; set; }
        private Dictionary<long, string> PlayersToConnectionIds { get; set; }

        public CommunicationManager()
        {
            Connections = new Dictionary<string, ConnectedPlayer>();
            ConnectedPlayersByTournament = new Dictionary<long, Dictionary<string, int>>();
            ConnectionIdPerTournament = new Dictionary<string, long>();
            PlayersToConnectionIds = new Dictionary<long, string>();
        }

        public void AddConnection(string connectionId, ConnectedPlayer playerOnTable)
        {
            Connections[connectionId] = playerOnTable;
        }

        public void RemoveConnection(string connectionId)
        {
            if (Connections.ContainsKey(connectionId))
            {
                Connections.Remove(connectionId);
            }
            else if (ConnectionIdPerTournament.ContainsKey(connectionId))
            {
                var tournamentId = ConnectionIdPerTournament[connectionId];
                ConnectionIdPerTournament.Remove(connectionId);
                ConnectedPlayersByTournament[tournamentId].Remove(connectionId);
            }
        }

        public void AddTournament(long tournamentId)
        {
            ConnectedPlayersByTournament[tournamentId] = new Dictionary<string, int>();
        }

        public void AddTournamentConnection(long tournamentId, int playerId, string connectionId)
        {
            ConnectionIdPerTournament[connectionId] = tournamentId;
            ConnectedPlayersByTournament[tournamentId][connectionId] = playerId;
        }
    }
}