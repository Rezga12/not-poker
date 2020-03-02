using System;
using System.Collections.Generic;
using System.Globalization;
using PokerTournamentLibrary;

namespace GameLogic.Tournament
{
    public class BaseTournament
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public TournamentType Type { get; set; }
        public TournamentState State { get; set; }
        public DateTime RegistrationStartDate { get; set; }
        public DateTime StartDate { get; set; }        
        public DateTime EndDate { get; set; }
        public int Entries { get; set; }
        public BuyIn BuyIn { get; set; }
        public decimal PrizePool { get; set; }        
        public TournamentSpeed Speed { get; set; }
        public BlindStructure BlindStructure { get; set; }
        public AwardStructure AwardStructure { get; set; }
        public Break Break { get; set; }
        public int MinPlayers { get; set; }
        public int MaxPlayers { get; set; }
        public int PlayersPerTable { get; set; }
        public PokerGame Game { get; set; }
        //public TimeSpan  { get; set; }
        //public TimeSpan LateRegistration { get; set; }
        // public List<CultureInfo> ChatLanguages { get; set; }

        // Tourney duration properties
        public decimal TotalPrizePool { get; set; }

        public List<Player> RegisteredPlayers { get; set; }
        
        // public TourneyStack TourneyStack { get; set; }

        public BaseTournament()
        {
            RegisteredPlayers = new List<Player>();
        }
    }
    
}