using System.Collections.Generic;
using Lobby.Models;

namespace Lobby.Managers
{
    public class CommunicationManager
    {
        public Dictionary<string,ConnectedPlayer> Connections { get; }
        public Dictionary<long, Dictionary<string, int>> ConnectedPlayersByTournament { get; }
        public Dictionary<string, long> ConnectionIdPerTournamentLobby { get; }
        
        public Dictionary<int, string> PokerRoomConnections { get; }
        public Dictionary<string, int> PokerRoomConnectionsReverse { get; }

        public Dictionary<long, Dictionary<int, string>> ConnectedPlayersByTournamentReverse { get; }

        public CommunicationManager()
        {
            Connections = new Dictionary<string, ConnectedPlayer>();
            ConnectedPlayersByTournament = new Dictionary<long, Dictionary<string, int>>();
            ConnectedPlayersByTournamentReverse = new Dictionary<long, Dictionary<int, string>>();
            ConnectionIdPerTournamentLobby = new Dictionary<string, long>();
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
        }

        public void AddTournament(long tournamentId)
        {
            ConnectedPlayersByTournament[tournamentId] = new Dictionary<string, int>();
            ConnectedPlayersByTournamentReverse[tournamentId] = new Dictionary<int, string>();
        }

        public void AddTournamentConnection(long tournamentId, int playerId, string connectionId)
        {
            ConnectionIdPerTournamentLobby[connectionId] = tournamentId;
            ConnectedPlayersByTournament[tournamentId][connectionId] = playerId;
            ConnectedPlayersByTournamentReverse[tournamentId][playerId] = connectionId;
        }

        public void RemoveTournamentConnection(string connectionId)
        {
            var tournamentId = ConnectionIdPerTournamentLobby[connectionId];
            var playerId = ConnectedPlayersByTournament[tournamentId][connectionId];
            ConnectedPlayersByTournament[tournamentId].Remove(connectionId);
            ConnectedPlayersByTournamentReverse[tournamentId].Remove(playerId);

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