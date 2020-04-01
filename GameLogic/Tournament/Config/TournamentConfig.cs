using System;
using System.Collections.Generic;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament.Config
{
    public class TournamentConfig
    {
        public string Name { get; set; }
        public TournamentType Type { get; set; }
        public TournamentStartType StartType { get; set; }
        
        public DateTime RegistrationStartDate { get; set; }
        public DateTime StartDate { get; set; }        
        public DateTime EndDate { get; set; }

        public BlindStructure BlindStructure { get; set; }
        public AwardStructure AwardStructure { get; set; }
        public int MaxPlayersPerTable { get; set; }
        public int MaxPlayers { get; set; }
        public int MinPlayers { get; set; }

        public int TourneyRakeAmount { get; set; }
        
        public int BuyInAmount { get; set; }
        public int StartingChips { get; set; }

        public List<Level> Levels { get; set; }
        public List<Award> Awards { get; set; }
        
        public List<Break> Breaks { get; set; }

        public long StartsIn { get; set; }
        public long UnregistrationLimit { get; set; }

        public List<int> NumEntries { get; set; }
        public List<int> PlacesPaid { get; set; }

        public bool LateRegistration { get; set; }
        public long LateRegistrationTime { get; set; } = 100;

        public bool AddOn { get; set; }
        public int AddOnChips { get; set; }
        public int AddOnPrice { get; set; }
        public bool ReEntry { get; set; }
        public int ReEntryAmount { get; set; }
        public int ReEntryPrice { get; set; }

        public bool ReBuy { get; set; }
        public int ReBuyAmount { get; set; }
        public int ReBuyPrice { get; set; }
        public long ReBuyTime{ get; set; }
    }
}