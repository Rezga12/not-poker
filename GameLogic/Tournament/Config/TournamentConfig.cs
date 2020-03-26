using System;
using System.Collections.Generic;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament.Config
{
    public class TournamentConfig
    {
        public string Name { get; set; }
        public TournamentType Type { get; set; }
        
        public DateTime RegistrationStartDate { get; set; }
        public DateTime StartDate { get; set; }        
        public DateTime EndDate { get; set; }

        public BlindStructure BlindStructure { get; set; }
        public AwardStructure AwardStructure { get; set; }
        public int MaxPlayersPerTable { get; set; }
        public int MaxPlayers { get; set; }
        
        public int TourneyRakeAmount { get; set; }
        
        public int BuyInAmount { get; set; }
        public int StartingChips { get; set; }

        public List<Level> Levels { get; set; }
        public List<Award> Awards { get; set; }
        
        public List<Break> Breaks { get; set; }
    }
}