using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLogic
{
    public class PlayerManager
    {
        public Dictionary<int, Player> Players { get; }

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

        public List<Player> GetTableList()
        {
            return Players.Values.ToList();
        }
    }
}
