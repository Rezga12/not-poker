using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Timers;
using GameLogic.Tournament.Enums;
using PokerTournamentLibrary;

namespace GameLogic.Tournament
{
    public class BaseTournament
    {
        public TournamentState State { get; set; }
        public int Entries { get; set; }

        public decimal PrizePool { get; set; }
        public PokerGame Game { get; set; }

        public TournamentConfig TournamentConfig { get; set; }

        public Dictionary<int, Player> RegisteredPlayers { get; set; }

        public Timer InitTimer{ get; set; }

        public BaseTournament(PokerGame pokerGame)
        {
            RegisteredPlayers = new Dictionary<int, Player>();
            Game = pokerGame;
            
            InitTimer = new Timer()
            {
                Interval = 10000,
                AutoReset = false,
            };

            InitTimer.Elapsed += (sender, args) => InitializeTournament();
        }

        public bool RegisterPlayer(Player player)
        {
            // Cases of failure
            
            if (RegisteredPlayers.ContainsKey(player.Id) || player.TotalAmount < TournamentConfig.BuyInAmount)
            {
                return false;
            }
            
            
            player.TotalAmount -= TournamentConfig.BuyInAmount;
            PrizePool += TournamentConfig.BuyInAmount - TournamentConfig.TourneyRakeAmount;
            RegisteredPlayers.Add(player.Id, player);

            return true;
        }

        public bool UnregisterPlayer(Player player)
        {
            if (!RegisteredPlayers.ContainsKey(player.Id))
            {
                return false;
            }
            
            player.TotalAmount += TournamentConfig.BuyInAmount;
            PrizePool -= TournamentConfig.BuyInAmount - TournamentConfig.TourneyRakeAmount;
            RegisteredPlayers.Remove(player.Id);
            
            return true;
        }

        private void InitializeTournament()
        {
            
        }
    }
    
}