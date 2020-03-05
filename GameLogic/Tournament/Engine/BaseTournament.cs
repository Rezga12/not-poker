using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using GameLogic.Table;
using GameLogic.Tournament.Enums;
using PokerTournamentLibrary;

namespace GameLogic.Tournament
{
    public class BaseTournament
    {
        public delegate Task TableCreated(TournamentTable table, BaseTournament tournament);
        public event TableCreated TableCreatedEvent;
        
        public long Id { get; set; }
        public TournamentState State { get; set; }
        public int NumEntries { get; set; }

        public decimal PrizePool { get; set; }
        public PokerGame Game { get; set; }

        public TournamentConfig TournamentConfig { get; set; }

        public Dictionary<int, Player> RegisteredPlayers { get; set; }
        
        public Dictionary<int, TournamentTable> TournamentTables { get; set; }

        public Timer InitTimer{ get; set; }

        public BaseTournament(long id, PokerGame pokerGame)
        {
            Id = id;
            RegisteredPlayers = new Dictionary<int, Player>();
            Game = pokerGame;
            
            InitTimer = new Timer()
            {
                Interval = 5000, // Hardcoded for testing purposes
                AutoReset = false,
            };

            InitTimer.Elapsed += (sender, args) => InitializeTournament();
            State = TournamentState.Registering;
            
            TournamentTables = new Dictionary<int, TournamentTable>();
        }

        public virtual bool RegisterPlayer(Player player)
        {
            // Cases of failure
            
            if (RegisteredPlayers.ContainsKey(player.Id) || 
                player.TotalAmount < TournamentConfig.BuyInAmount || 
                State != TournamentState.Registering)
            {
                return false;
            }

            player.TotalAmount -= TournamentConfig.BuyInAmount;
            PrizePool += TournamentConfig.BuyInAmount - TournamentConfig.TourneyRakeAmount;
            RegisteredPlayers.Add(player.Id, player);
            NumEntries++;

            return true;
        }

        public bool UnregisterPlayer(Player player)
        {
            if (!RegisteredPlayers.ContainsKey(player.Id) || 
                State != TournamentState.Registering)
            {
                return false;
            }
            
            player.TotalAmount += TournamentConfig.BuyInAmount;
            PrizePool -= TournamentConfig.BuyInAmount - TournamentConfig.TourneyRakeAmount;
            RegisteredPlayers.Remove(player.Id);
            NumEntries--;
            
            return true;
        }

        private void InitializeTournament()
        {
            var table = new TournamentTable(4, "TournamentTestTable", Game, 6, TournamentConfig.StartingChips);
            table.SeatPlayers(RegisteredPlayers.Values.ToList());
            TournamentTables.Add(table.Id, table);
            TableCreatedEvent?.Invoke(table, this);
        }
    }
    
}