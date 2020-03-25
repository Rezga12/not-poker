using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using GameLogic;
using Lobby.Models;

namespace Lobby.Repositories
{
    public class PlayerRepository
    {
        public ConcurrentDictionary<string, PlayerInfoModel> Players { get; set; }
        private ConcurrentDictionary<string, int> Usernames;

        public PlayerRepository()
        {
            Players = new ConcurrentDictionary<string, PlayerInfoModel>();
            Usernames = new ConcurrentDictionary<string, int>();
            
            Usernames["rezga"] = 1;
            Usernames["gio"] = 2;
            Usernames["dato"] = 3;
            Usernames["alex"] = 4;
        }

        public PlayerInfoModel GetPlayerInfoBySessionId(string sessionId)
        {
            if (Players.TryGetValue(sessionId, out var playerInfo))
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
            var result = true;
            var playerId = username.GetHashCode();

            var added = Players.TryAdd(sessionId, new PlayerInfoModel()
            {
                Id = playerId,
                Name = username,
            });

            return result;
        }
    }
}