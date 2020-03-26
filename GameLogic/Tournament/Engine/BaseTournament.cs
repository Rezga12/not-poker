using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using GameLogic.Enums;
using GameLogic.Table;
using GameLogic.Tournament.Config;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament.Engine
{
    public class BaseTournament
    {
        public delegate void TableCreated(TournamentTable table, BaseTournament tournament);

        public delegate void PlayerReassigned(BaseTournament tournament, PlayerOnTable playerOnTable);

        public event PlayerReassigned PlayerReassignedEvent;
        public event TableCreated TableCreatedEvent;

        public delegate Task TournamentLobbyUpdate(BaseTournament tournament);
        public event TournamentLobbyUpdate TournamentLobbyUpdateEvent;

        public event TournamentLobbyUpdate TournamentStartedEvent;
        
        public long Id { get; set; }
        public TournamentState State { get; set; }
        public int NumEntries { get; set; }

        public decimal PrizePool { get; set; }
        public PokerGame Game { get; set; }

        public TournamentConfig TournamentConfig { get; set; }
        public BlindStructure BlindStructure { get; set; }
        public BreakStructure BreakStructure { get; }
        public ConcurrentDictionary<int, PlayerOnTable> RegisteredPlayers { get; set; }
        public Dictionary<int, TournamentTable> TournamentTables { get; set; }
        public Timer InitTimer{ get; set; }
        public Timer LevelTimer { get; set; }
        public List<PlayerOnTable> TempLooserList { get; set; }
        public List<Player> LeaderBoard { get; set; }
        public int ActivePlayerNum { get; set; }
        
        private readonly object _registerLock = new object();
        private readonly object _handFinishedLock = new object(); 
        public BaseTournament(long id, PokerGame pokerGame)
        {
            Id = id;
            RegisteredPlayers = new ConcurrentDictionary<int, PlayerOnTable>();
            Game = pokerGame;
            TournamentConfig = TournamentConfigCreator.GetTournamentMethod();
            BlindStructure = new BlindStructure(TournamentConfig.Levels);
            
            BreakStructure = new BreakStructure(TournamentConfig.Breaks);
            BreakStructure.BreakFinishedEvent += HandleBreakFinished;
            BreakStructure.BreakStartedEvent += HandleBreakStarted;
            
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
            var playerOnTable = new PlayerOnTable(player, TournamentConfig.StartingChips);
            RegisteredPlayers.TryAdd(player.Id, playerOnTable);

            lock (_registerLock)
            {
                NumEntries++;
            }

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
            RegisteredPlayers.TryRemove(player.Id, out var removedPlayer);
            NumEntries--;
            
            return true;
        }

        private List<int> CalculateStartingTableDistributions()
        {
            var startingTablesNum =
                (int)Math.Ceiling((double) RegisteredPlayers.Count / TournamentConfig.MaxPlayersPerTable);
            var playersPerTableNum = RegisteredPlayers.Count / startingTablesNum;
            var playersPerTableNumReminder = RegisteredPlayers.Count % startingTablesNum;
            
            var result = new List<int>();
            while (startingTablesNum > 0)
            {
                result.Add(playersPerTableNum);
                if (playersPerTableNumReminder > 0)
                {
                    result[^1]++;
                    playersPerTableNumReminder--;
                }
                
                startingTablesNum--;
            }

            return result;
        }

        private void InitializeTournament()
        {
            var startingTablePlayerCountList = CalculateStartingTableDistributions();
            var playersToSit = RegisteredPlayers.Values.ToList();
            ActivePlayerNum = RegisteredPlayers.Count;

            for (var i = 0; i < startingTablePlayerCountList.Count; i++)
            {
                var playerCount = startingTablePlayerCountList[i];
                var table = new TournamentTable(4 + i, "TournamentTestTable", new NoLimitTexasHoldem(new Stakes(10, 20, 0), true, false), 
                    TournamentConfig.MaxPlayersPerTable,
                    this);
                
                table.SeatPlayers(playersToSit.Take(playerCount).ToList());
                playersToSit = playersToSit.Skip(playerCount).ToList();
                TournamentTables.Add(table.Id, table);
                TableCreatedEvent?.Invoke(table, this);
            }

            LevelTimer.Start();
            TournamentLobbyUpdateEvent?.Invoke(this);
            TournamentStartedEvent?.Invoke(this);

            RunTournamentTables();
            
            // break timer start
            BreakStructure.StartCountdownToNextBreak();
        }

        public void LeaveTournament(PlayerOnTable playerOnTable)
        {
            TempLooserList.Add(playerOnTable);
            playerOnTable.StartingStack = 0;
            ActivePlayerNum--;
        }

        public void DistributeDefeatedPlayersOnLeaderBoard()
        {
            TempLooserList = TempLooserList.OrderBy(p => p.StartingStack).ToList();
            foreach (var looser in TempLooserList)
            {
                LeaderBoard.Add(looser.Player);
            }
            
            TempLooserList.Clear();
        }

        private void RunTournamentTables()
        {
            foreach (var table in TournamentTables.Values)
            {
                table.RunIfPossible();
            }
        }

        private void HandleBreakFinished()
        {
            RunTournamentTables();
        }
        
        private void HandleBreakStarted()
        {
            Console.WriteLine("break started for tuournament!");
        }

        public void TableHandFinished(TournamentTable table)
        {
            lock (_handFinishedLock)
            {
                table.ClearLooserPlayers();
                DistributeDefeatedPlayersOnLeaderBoard();

                if (IsTournamentFinished())
                {
                    table.ClearTable();
                    DistributeDefeatedPlayersOnLeaderBoard();

                    PrintWinnerList();

                    table.InvokeTableUpdateHandler();
                }
                else
                {
                    ReAssignPlayersIfNecessary(table);

                    if (!BreakStructure.Break)
                    {
                        table.RunIfPossible();
                    }
                    else
                    {
                        // ToDo notify table about the break.
                        if (table.NumPlayers != 0)
                        {
                            table.TableState = TableState.GameOnBreak;
                            Console.WriteLine("one table broke");
                        }
                        
                        table.InvokeTableUpdateHandler();
                    }
                }
            }

            TournamentLobbyUpdateEvent?.Invoke(this);
        }

        private void ReAssignPlayersIfNecessary(TournamentTable table)
        {
            //var totalPlayerNum = TournamentTables.Values.Sum(tb => tb.NumPlayers);
            var tableList = TournamentTables.Values.OrderBy(tb => tb.NumPlayers).ToList();
            
            //case for reducing table number
            if ((TournamentTables.Count - 1) * TournamentConfig.MaxPlayersPerTable >= ActivePlayerNum)
            {
                BreakTable(table);
            }
            //case when we have to relocate several players from on table to another
            else if (table.NumPlayers - 2 >= tableList.First().NumPlayers)
            {
                SplitTable(table, tableList);
            }

        }
        
        // TODO Remove From table manager aswell
        private void BreakTable(TournamentTable table)
        {
            TournamentTables.Remove(table.Id);
            var count = table.NumPlayers;
            var tableList = TournamentTables.Values.OrderBy(t => t.NumPlayers).ToList();
            var numPlayerList = tableList.Select(t => t.NumPlayers).ToList();
            var incrementMapList = GetTablePlayerIncrementList(numPlayerList, table.NumPlayers);

            for (var i=0;i<incrementMapList.Count;i++)
            {
                if (table.NumPlayers < incrementMapList[i])
                {
                    Console.WriteLine("error");
                }

                TransferPlayers(table, tableList[i], incrementMapList[i]);
            }
        }
        
        // Relocate part of players from one table to other ones.
        private void SplitTable(TournamentTable table, List<TournamentTable> tableList)
        {
            var playersToRelocateNum = (table.NumPlayers - tableList.First().NumPlayers) / 2;
            var list = tableList.Where(t => t.Id != table.Id).ToList();
            var incrementMapList = GetTablePlayerIncrementList(list.Select(t => t.NumPlayers).ToList(), playersToRelocateNum);
            
            for (var i=0;i<incrementMapList.Count;i++)
            {
                TransferPlayers(table, list[i], incrementMapList[i]);
            }
        }
        
        
        /*
         * Transferring number of specified players from one table to another.
         * sourceTable should be in waiting state
         */
        private void TransferPlayers(TournamentTable sourceTable, TournamentTable destTable, int numPlayers)
        {
            while (numPlayers-- > 0)
            {
                TransferRandomPlayer(sourceTable, destTable);
            }

            destTable.InvokeTableUpdateHandler();
        }
        
        /*
         * Transferring random player from one table to another
         * sourceTable should be in waiting state
         */
        private void TransferRandomPlayer(TournamentTable sourceTable, TournamentTable destTable)
        {
            var playerOnTable = sourceTable.GetRandomPlayer();
            playerOnTable.Seat.EmptySeat();
            sourceTable.InvokeStandFromSeat(playerOnTable, playerOnTable.Seat.Table.Id);

            var newSeat = destTable.GetRandomEmptySeat();
            var newPlayerOnTable = new PlayerOnTable(playerOnTable.Player, playerOnTable.ChipAmount);
            newSeat.ReserveSeat(newPlayerOnTable.Player);
            newSeat.SitPlayer(newPlayerOnTable);
            newPlayerOnTable.AddSeat(newSeat);
            newPlayerOnTable.Player.PlayerOnTables.Add(newPlayerOnTable);
            
            PlayerReassignedEvent?.Invoke(this, newPlayerOnTable);
        }
        
        /*
         * calculate how much players we have to sit on specific table
         * calculations are performed according to the number of players
         * we have to transfer and the number of players on each table
         * the algorithm tries to achieve as balanced distribution
         * as possible
         */
        public static List<int> GetTablePlayerIncrementList(List<int> numPlayerList, int brokenTablePLayerNum)
        {
            var result = numPlayerList.Select(i => 0).ToList();

            while (brokenTablePLayerNum > 0)
            {
                for (var i=0;i<numPlayerList.Count;i++)
                {
                    if (--brokenTablePLayerNum < 0)
                    {
                        break;
                    }

                    result[i]++;
                    numPlayerList[i]++;
                    if (i == numPlayerList.Count - 1 || numPlayerList[i] <= numPlayerList[i+1])
                    {
                        break;
                    }
                }
            }

            return result;
        }
        
        

        // TODO different finishing rules for different kinds of tournament
        // May be taken from tournament config
        private bool IsTournamentFinished()
        {
            var numPlayers = TournamentTables.Values.Sum(table => table.NumPlayers);
            return numPlayers <= 1;
        }
        
        // TEMP METHOD
        private void PrintWinnerList()
        {
            Console.WriteLine("---- LEADERBOARD ----");
            NumberFormatInfo setPrecision = new NumberFormatInfo();
            setPrecision.NumberDecimalDigits = 2;
            for (var i=LeaderBoard.Count-1;i>=0;i--)
            {
                var place = LeaderBoard.Count - i - 1;
                decimal reward = 0;
                if (TournamentConfig.Awards.Count > place)
                {
                    reward = PrizePool * TournamentConfig.Awards[place].AwardPercentage;
                }
                    
                Console.WriteLine($"{LeaderBoard.Count-i}. {LeaderBoard[i].Nickname} ::: ${(reward).ToString("N", setPrecision)}");
            }
        }
    }
}