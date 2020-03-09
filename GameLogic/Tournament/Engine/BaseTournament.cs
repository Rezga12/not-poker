using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using GameLogic.Table;
using GameLogic.Tournament.Config;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament.Engine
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
        public BlindStructure BlindStructure { get; set; }

        public Dictionary<int, Player> RegisteredPlayers { get; set; }
        
        public Dictionary<int, TournamentTable> TournamentTables { get; set; }

        public Timer InitTimer{ get; set; }
        public Timer LevelTimer { get; set; }

        public List<PlayerOnTable> TempLooserList { get; set; }

        public List<Player> LeaderBoard { get; set; }

        public BaseTournament(long id, PokerGame pokerGame)
        {
            Id = id;
            RegisteredPlayers = new Dictionary<int, Player>();
            Game = pokerGame;
            TournamentConfig = TournamentConfigCreator.GetTournamentMethod();
            BlindStructure = new BlindStructure(TournamentConfig.Levels);
            
            InitTimer = new Timer()
            {
                Interval = 5000, // Hardcoded for testing purposes
                AutoReset = false,
            };
            InitTimer.Elapsed += (sender, args) => InitializeTournament();
            
            LevelTimer = new Timer()
            {
                Interval = BlindStructure.CurrentLevelPeriod(),
                AutoReset = false,
            };
            LevelTimer.Elapsed += (sender, args) =>
            {
                BlindStructure.ChangeLevel();
                LevelTimer.Interval = BlindStructure.CurrentLevelPeriod();
            }; 
            
            State = TournamentState.Registering;
            TournamentTables = new Dictionary<int, TournamentTable>();
            TempLooserList = new List<PlayerOnTable>();
            LeaderBoard = new List<Player>();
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
            var table = new TournamentTable(4, "TournamentTestTable", Game, 6, this);
            table.SeatPlayers(RegisteredPlayers.Values.ToList());
            TournamentTables.Add(table.Id, table);
            TableCreatedEvent?.Invoke(table, this);
            
            table.RunIfPossible();
            LevelTimer.Start();
        }

        public void LeaveTournament(PlayerOnTable playerOnTable)
        {
            TempLooserList.Add(playerOnTable);
        }

        public void DistributeDefeatedPlayersOnLeaderBoard()
        {
            TempLooserList = TempLooserList.OrderBy(p => p.StartingStack).ToList();
            foreach (var looser in TempLooserList)
            {
                LeaderBoard.Add(looser.Player);
            }
        }
    }
}