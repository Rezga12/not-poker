using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using GameLogic;

namespace Lobby.Managers
{
    public class PlayerManager
    {
        private ConcurrentDictionary<int, Player> Players { get; }

        public PlayerManager()
        {
            Players = new ConcurrentDictionary<int, Player>();
        }

        public void AddPlayer(int playerId, Player player)
        {
            Players.TryAdd(playerId, player);
        }

        public void RemovePlayer(int playerId)
        {
            Players.TryRemove(playerId, out var player);
        }

        public Player GetPlayer(int playerId)
        {
            return Players.TryGetValue(playerId, out var player) ? player : null;
        }

        public List<Player> GetPlayerList()
        {
            return Players.Values.ToList();
        }

        public bool HasPlayer(int playerId)
        {
            return Players.ContainsKey(playerId);
        }
    }
}
