using System;
using System.Collections.Generic;
using GameLogic;
using Lobby.Models;

namespace Lobby.Repositories
{
    public class PlayerRepository
    {
        private Dictionary<string, PlayerInfoModel> Players;
        private Dictionary<string, int> Usernames;

        public PlayerRepository()
        {
            Players = new Dictionary<string, PlayerInfoModel>();
            Usernames = new Dictionary<string, int>();
            
            Usernames["rezga"] = 1;
            Usernames["gio"] = 2;
            Usernames["dato"] = 3;
            Usernames["alex"] = 4;
        }

        public PlayerInfoModel GetPlayerInfoBySessionId(string sessionId)
        {
            if (Players.TryGetValue(sessionId,out var playerInfo))
            {
                return playerInfo;
            }
            else
            {
                return null;
            }
        }

        public bool SavePlayerSession(string sessionId, string username)
        {    
            Console.WriteLine(username);
            // var result = Usernames.TryGetValue(username.ToLower(), out var playerId);
            var result = true;
            var playerId = username.GetHashCode();
            Console.WriteLine(playerId);
            Console.WriteLine(result);

            if (result)
            {
                Players[sessionId] = new PlayerInfoModel()
                {
                    Id = playerId,
                    Name = username,
                };
            }

            return result;
        }
    }
}