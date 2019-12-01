using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLogic
{
    public class PlayerManager
    {
        private Dictionary<int, Player> Players { get; }

        public PlayerManager()
        {
            Players = new Dictionary<int, Player>();
        }

        public void AddPlayer(int playerId, Player player)
        {
            Players.Add(playerId, player);
        }

        public void RemovePlayer(int playerId)
        {
            Players.Remove(playerId);
        }

        public Player GetPlayer(int playerId)
        {
            return Players[playerId];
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
