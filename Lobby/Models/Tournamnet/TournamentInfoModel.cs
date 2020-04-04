using System.Collections.Generic;
using GameLogic;
using GameLogic.Tournament;
using GameLogic.Tournament.Enums;
using Lobby.Models.Table;
using Lobby.Models.Tournament;

namespace Lobby.Models.Tournamnet
{
    public class TournamentInfoModel
    {
        public long Id { get; set; }

        public TournamentStartType StartType { get; set; }

        public TournamentState State { get; set; }
        public string Name { get; set; }
        public List<TournamentPlayerInfoModel> Players { get; set; }
        public List<TableInfoModel> Tables { get; set; }
        public bool UserRegistered { get; set; }

        public long TimeLeft { get; set; }
        public long LateRegistrationTimeLeft { get; set; }

        public int MaxPlayers { get; set; }
        public int MinPlayers { get; set; }

        public bool UnregisterAvailable { get; set; }
        public bool RegisterAvailable { get; set; }
        public bool UserCanReenter { get; set; }

        public int UserTableId { get; set; }

        public int NumEntries { get; set; }
        public int ReBuys { get; set; }
        public int AddOns { get; set; }
        public decimal PrizePool { get; set; }

        public List<EntryModel> Entries { get; set; }

        public List<Award> LeaderBoard { get; set; }

        public int CurrentLevel { get; set; }
        public Stakes CurrentStakes { get; set; }
    }
}