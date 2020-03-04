using System;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament
{
    public class TournamentConfig
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public TournamentType Type { get; set; }
        
        public DateTime RegistrationStartDate { get; set; }
        public DateTime StartDate { get; set; }        
        public DateTime EndDate { get; set; }

        public BlindStructure BlindStructure { get; set; }
        public AwardStructure AwardStructure { get; set; }
        public int PlayersPerTable { get; set; }
        public int MaxPlayers { get; set; }
        
        public int TourneyRakeAmount { get; set; }
        
        public int BuyInAmount { get; set; }
        public long StartingChips { get; set; }
    }
}