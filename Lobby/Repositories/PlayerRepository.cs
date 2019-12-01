using System.Collections.Generic;
using GameLogic;

namespace Lobby.Repositories
{
    public class PlayerRepository
    {
        private Dictionary<string, int> Players;
        private Dictionary<string, int> Usernames;

        public PlayerRepository()
        {
            Players = new Dictionary<string, int>();
            Usernames = new Dictionary<string, int>();
            
            Usernames["rezga"] = 1;
            Usernames["gio"] = 2;
            Usernames["dato"] = 3;
        }

        public int GetPlayerIdBySession(string sessionId)
        {
            if (Players.TryGetValue(sessionId,out var playerId))
            {
                return playerId;
            }
            else
            {
                return -1;
            }
        }

        public bool SavePlayerSession(string sessionId, string username)
        {
            bool result = Usernames.TryGetValue(username.ToLower(), out var playerId);

            if (result)
            {
                Players[sessionId] = playerId;
            }

            return result;
        }
    }
}