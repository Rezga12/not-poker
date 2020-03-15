using System.Collections.Concurrent;
using System.Collections.Generic;
using Lobby.Models;

namespace Lobby.Managers
{
    public class CommunicationManager
    {
        public ConcurrentDictionary<string,ConnectedPlayer> Connections { get; }
        public ConcurrentDictionary<long, ConcurrentDictionary<string, int>> ConnectedPlayersByTournament { get; }
        public ConcurrentDictionary<string, long> ConnectionIdPerTournamentLobby { get; }
        
        public ConcurrentDictionary<int, string> PokerRoomConnections { get; }
        public ConcurrentDictionary<string, int> PokerRoomConnectionsReverse { get; }

        public ConcurrentDictionary<long, ConcurrentDictionary<int, string>> ConnectedPlayersByTournamentReverse { get; }

        public CommunicationManager()
        {
            Connections = new ConcurrentDictionary<string, ConnectedPlayer>();
            ConnectedPlayersByTournament = new ConcurrentDictionary<long, ConcurrentDictionary<string, int>>();
            ConnectedPlayersByTournamentReverse = new ConcurrentDictionary<long, ConcurrentDictionary<int, string>>();
            ConnectionIdPerTournamentLobby = new ConcurrentDictionary<string, long>();
            PokerRoomConnections = new ConcurrentDictionary<int, string>();
            PokerRoomConnectionsReverse = new ConcurrentDictionary<string, int>();
        }

        public void AddConnection(string connectionId, ConnectedPlayer playerOnTable)
        {
            Connections[connectionId] = playerOnTable;
        }

        public void RemoveConnection(string connectionId)
        {
            if (Connections.ContainsKey(connectionId))
            {
                Connections.TryRemove(connectionId, out var connection);
            }
        }

        public void AddTournament(long tournamentId)
        {
            ConnectedPlayersByTournament[tournamentId] = new ConcurrentDictionary<string, int>();
            ConnectedPlayersByTournamentReverse[tournamentId] = new ConcurrentDictionary<int, string>();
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
            ConnectedPlayersByTournament[tournamentId].TryRemove(connectionId, out var playerId);
            ConnectedPlayersByTournamentReverse[tournamentId].TryRemove(playerId, out var connection);

        }

        public void AddConnectionToPokerRoom(int playerId, string connectionId)
        {
            PokerRoomConnections.TryAdd(playerId, connectionId);
            PokerRoomConnectionsReverse.TryAdd(connectionId, playerId);
        }

        public void RemoveConnectionFromPokerRoom(string connectionId)
        {
            var playerId = PokerRoomConnectionsReverse[connectionId];
            PokerRoomConnections.TryRemove(playerId, out var obj1);
            PokerRoomConnectionsReverse.TryRemove(connectionId, out var obj2);
        }
    }
}