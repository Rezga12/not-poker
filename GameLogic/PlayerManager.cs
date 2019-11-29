using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLogic
{
    public class PlayerManager
    {
        public Dictionary<string, Player> Players { get; }

        public PlayerManager()
        {
            Players = new Dictionary<string, Player>();
        }

        public void AddPlayer(string sessionId, Player player)
        {
            Players.Add(sessionId, player);
        }

        public void RemovePlayer(string sessionId)
        {
            Players.Remove(sessionId);
        }

        public List<Player> GetTableList()
        {
            return Players.Values.ToList();
        }
    }
}
