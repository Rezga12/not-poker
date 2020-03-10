using System.Collections.Generic;
using Lobby.Models;

namespace Lobby.Managers
{
    public class CommunicationManager
    {
        public Dictionary<string,ConnectedPlayer> Connections { get; set; }
        public Dictionary<long, Dictionary<string, int>> ConnectedPlayersByTournament { get; set; }
        private Dictionary<string, long> ConnectionIdPerTournament { get; set; }
        
        private Dictionary<int, string> PokerRoomConnections { get; set; }
        public Dictionary<string, int> PokerRoomConnectionsReverse { get; set; }

        public CommunicationManager()
        {
            Connections = new Dictionary<string, ConnectedPlayer>();
            ConnectedPlayersByTournament = new Dictionary<long, Dictionary<string, int>>();
            ConnectionIdPerTournament = new Dictionary<string, long>();
            PokerRoomConnections = new Dictionary<int, string>();
            PokerRoomConnectionsReverse = new Dictionary<string, int>();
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

        public void AddConnectionToPokerRoom(int playerId, string connectionId)
        {
            PokerRoomConnections.Add(playerId, connectionId);
            PokerRoomConnectionsReverse.Add(connectionId, playerId);
        }

        public void RemoveConnectionFromPokerRoom(string connectionId)
        {
            var playerId = PokerRoomConnectionsReverse[connectionId];
            PokerRoomConnections.Remove(playerId);
            PokerRoomConnectionsReverse.Remove(connectionId);
        }
    }
}