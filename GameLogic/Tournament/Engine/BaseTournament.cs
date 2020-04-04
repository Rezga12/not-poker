using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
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

        public TournamentStartType TournamentStartType { get; set; }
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

        public Timer LateRegistrationTimer { get; set; }
        private Stopwatch _lateRegistrationStopwatch;
        public List<PlayerOnTable> TempLooserList { get; set; }
        public List<Player> LeaderBoard { get; set; }
        public int ActivePlayerNum { get; set; }

        public bool UnregisterAvailable { get; set; }
        public bool RegistrationAvailable { get; set; }

        public int PayoutPlacesIndex { get; set; }

        public int AddOnNum { get; set; }
        public int ReBuyNum { get; set; }

        public List<Award> FinalLiderBoard { get; set; }

        private int _tableIndexCounter;
        
        private readonly object _registerLock = new object();
        private readonly object _handFinishedLock = new object(); 
        
        public BaseTournament(long id, PokerGame pokerGame, string configFIle)
        {
            Id = id;
            RegisteredPlayers = new ConcurrentDictionary<int, PlayerOnTable>();
            Game = pokerGame;
            TournamentConfig = TournamentConfigCreator.GetTournamentMethod(configFIle);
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
            
            LateRegistrationTimer = new Timer()
            {
                Interval = TournamentConfig.LateRegistrationTime,
                AutoReset = false,
            };
            LateRegistrationTimer.Elapsed += (sender, args) => LateRegistrationFinishedHandler();
            _lateRegistrationStopwatch = new Stopwatch();
            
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

            UnregisterAvailable = true;
            RegistrationAvailable = true;
            _tableIndexCounter = 4;
            FinalLiderBoard = new List<Award>();
        }

        public virtual void Start()
        {
            
        }
        
        public virtual long GetTimeLeft()
        {
            return 0;
        }

        public virtual bool RegisterPlayer(Player player)
        {
            lock (_registerLock)
            {
                // Cases of failure
                if (!RegistrationAvailable ||
                    RegisteredPlayers.ContainsKey(player.Id) || 
                    player.TotalAmount < TournamentConfig.BuyInAmount)
                {
                    return false;
                }
                
                player.TotalAmount -= TournamentConfig.BuyInAmount;
                PrizePool += TournamentConfig.BuyInAmount - TournamentConfig.TourneyRakeAmount;
                var playerOnTable = new PlayerOnTable(player, TournamentConfig.StartingChips);
                playerOnTable.AddOnPossible = TournamentConfig.AddOn;
                RegisteredPlayers.TryAdd(player.Id, playerOnTable);

                NumEntries++;

                if (NumEntries > TournamentConfig.NumEntries[PayoutPlacesIndex] && PayoutPlacesIndex < TournamentConfig.NumEntries.Count - 1)
                {
                    PayoutPlacesIndex++;
                }

                // If late registration
                if (State != TournamentState.Registering)
                {
                    var emptySitExists = SitPlayerOnMinimalTable(playerOnTable);

                    if (!emptySitExists)
                    {
                        // Create New Table
                        var table = GetNewTournamentTable();

                        // Sit Registered Player On New Table
                        var seat = table.GetRandomEmptySeat();
                        SeatPlayer(seat, playerOnTable);
                        
                        TournamentTables.Add(table.Id, table);
                        TableCreatedEvent?.Invoke(table, this);
                    }
                }
                
            }

            return true;
        }

        public bool ReEnter(Player player)
        {
            lock (_registerLock)
            {
                if (!RegistrationAvailable ||
                    !RegisteredPlayers.ContainsKey(player.Id) || 
                    player.TotalAmount < TournamentConfig.BuyInAmount)
                {
                    return false;
                }

                RegisteredPlayers.TryGetValue(player.Id, out var playerOnTable);

                var emptySitExists = SitPlayerOnMinimalTable(playerOnTable);
                playerOnTable.ReEntryPossible = false;
                playerOnTable.Player.TotalAmount -= TournamentConfig.ReEntryPrice;
                playerOnTable.ChipAmount = TournamentConfig.ReEntryAmount;
                NumEntries++;

                if (!emptySitExists)
                {
                    var table = GetNewTournamentTable();
                    var seat = table.GetRandomEmptySeat();
                    SeatPlayer(seat, playerOnTable);
                        
                    TournamentTables.Add(table.Id, table);
                    TableCreatedEvent?.Invoke(table, this);
                }

                return true;
            }
        }

        public bool UnregisterPlayer(int playerId)
        {
            lock (_registerLock)
            {
                if (!RegisteredPlayers.TryGetValue(playerId, out var player) || !UnregisterAvailable)
                {
                    return false;
                }

                player.Player.TotalAmount += TournamentConfig.BuyInAmount;
                PrizePool -= TournamentConfig.BuyInAmount - TournamentConfig.TourneyRakeAmount;
                RegisteredPlayers.TryRemove(playerId, out var removedPlayer);
                NumEntries--;
                
                if (PayoutPlacesIndex > 0 && NumEntries <= TournamentConfig.NumEntries[PayoutPlacesIndex - 1])
                {
                    PayoutPlacesIndex--;
                }

                return true;
            }
        }

        private bool SitPlayerOnMinimalTable(PlayerOnTable playerOnTable)
        {
            var minimalTable = TournamentTables.Values.OrderBy(table => table.NumPlayers).First();
            var seat = minimalTable.GetRandomEmptySeat();

            if (seat is null)
            {
                return false;
            }

            SeatPlayer(seat, playerOnTable);

            return true;
        }

        private void SeatPlayer(Seat seat, PlayerOnTable playerOnTable)
        {
            seat.ReserveSeat(playerOnTable.Player);
            seat.SitPlayer(playerOnTable);
            playerOnTable.AddSeat(seat);
            playerOnTable.Player.PlayerOnTables.Add(playerOnTable);
            
            PlayerReassignedEvent?.Invoke(this, playerOnTable);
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
            lock (_registerLock)
            {
                State = TournamentState.Running;
                var startingTablePlayerCountList = CalculateStartingTableDistributions();
                var playersToSit = RegisteredPlayers.Values.ToList();
                ActivePlayerNum = RegisteredPlayers.Count;

                foreach (var playerCount in startingTablePlayerCountList)
                {
                    var table = GetNewTournamentTable();
                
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

                if (TournamentConfig.LateRegistration)
                {
                    LateRegistrationTimer.Start();
                    _lateRegistrationStopwatch.Start();
                }
                else
                {
                    RegistrationAvailable = false;
                    _lateRegistrationStopwatch.Reset();
                }
            }
        }

        private TournamentTable GetNewTournamentTable()
        {
            var result = new TournamentTable(_tableIndexCounter++, $"Table-{_tableIndexCounter}", 
                new NoLimitTexasHoldem(new Stakes(10, 20, 0), true, false), 
                TournamentConfig.MaxPlayersPerTable,
                this);

            if (BreakStructure.Break)
            {
                result.TableState = TableState.GameOnBreak;
            }

            return result;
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
                looser.ReEntryPossible = TournamentConfig.ReEntry;
            }
            
            TempLooserList.Clear();
        }

        private bool HavePayoutsBegun()
        {
            return RegisteredPlayers.Count - TempLooserList.Count <= TournamentConfig.PlacesPaid[PayoutPlacesIndex] + 1;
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
            lock (_registerLock)
            {
                table.ClearLooserPlayers();
                DistributeDefeatedPlayersOnLeaderBoard();

                if (HavePayoutsBegun())
                {
                    RegistrationAvailable = false;
                }

                if (IsTournamentFinished())
                {
                    table.ClearTable();
                    DistributeDefeatedPlayersOnLeaderBoard();
                
                    PrintWinnerList();
                    State = TournamentState.Completed;
                    TournamentInfoUpdate();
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

        public bool AddOn(int playerId)
        {
            if (!BreakStructure.Break)
            {
                Console.WriteLine("isn't break");
                return false;
            }
            
            var result = RegisteredPlayers.TryGetValue(playerId, out var playerOnTable);

            if (!result || !playerOnTable.AddOnPossible || playerOnTable.Seat.Table.TableState != TableState.GameOnBreak)
            {
                return false;
            }

            playerOnTable.Player.TotalAmount -= TournamentConfig.AddOnPrice;
            playerOnTable.ChipAmount += TournamentConfig.AddOnChips;
            playerOnTable.AddOnPossible = false;
            AddOnNum ++;

            return true;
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
            var tableList = TournamentTables.Values.OrderBy(t => t.NumPlayers).ToList();
            var numPlayerList = tableList.Select(t => t.NumPlayers).ToList();
            var incrementMapList = GetTablePlayerIncrementList(numPlayerList, table.NumPlayers);

            for (var i=0;i<incrementMapList.Count;i++)
            {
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

            if (!BreakStructure.Break && destTable.TableState == TableState.WaitingGame)
            {
                destTable.RunIfPossible();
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
            playerOnTable.State = PlayerOnTableState.WaitingNextHandToStart;
            SeatPlayer(newSeat, playerOnTable);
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

        private void LateRegistrationFinishedHandler()
        {
            lock (_registerLock)
            {
                RegistrationAvailable = false;
                _lateRegistrationStopwatch.Reset();
            }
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
            var awardPercentages = GetAwardPercentageList();
            for (var i=LeaderBoard.Count-1;i>=0;i--)
            {
                var place = LeaderBoard.Count - i - 1;
                decimal reward = 0;
                if (awardPercentages.Count > place)
                {
                    reward = PrizePool * (decimal)awardPercentages[place];
                }
                    
                Console.WriteLine($"{LeaderBoard.Count-i}. {LeaderBoard[i].Nickname} ::: ${(reward).ToString("N", setPrecision)}");
                FinalLiderBoard.Add(new Award()
                {
                    Amount = reward,
                    Nickname = LeaderBoard[i].Nickname,
                    Place = LeaderBoard.Count-i,
                });
            }
        }

        private List<double> GetAwardPercentageList()
        {
            for (int i=0;i<TournamentConfig.NumEntries.Count;i++)
            {
                if (RegisteredPlayers.Count < TournamentConfig.NumEntries[i])
                {
                    return TournamentConfigCreator.PrizePoolDistribution(RegisteredPlayers.Count,
                        TournamentConfig.PlacesPaid[i]);
                }
            }
            
            return TournamentConfigCreator.PrizePoolDistribution(RegisteredPlayers.Count,
                TournamentConfig.PlacesPaid[^1]);
        }

        public List<decimal> GetAwardMoneyList()
        {
            var list = GetAwardPercentageList();

            return list.Select(pct => (decimal) pct * PrizePool).ToList();
        }

        protected void TournamentInfoUpdate()
        {
            TournamentLobbyUpdateEvent?.Invoke(this);
        }

        public long GetLateRegTimeLeft()
        {
            return TournamentConfig.LateRegistrationTime - _lateRegistrationStopwatch.ElapsedMilliseconds;
        }

        public bool CanUserReEnter(int userId)
        {
            var result = RegisteredPlayers.TryGetValue(userId, out var playerOnTable);
            if (!result)
            {
                return false;
            }

            return State == TournamentState.Running && 
                   playerOnTable.ChipAmount <= 0 && 
                   TournamentConfig.ReEntry && 
                   RegistrationAvailable && 
                   playerOnTable.ReEntryPossible;
        }

        public bool ReBuy(int playerId)
        {
            var result = RegisteredPlayers.TryGetValue(playerId, out var playerOnTable);
            if (!result || !TournamentConfig.ReBuy || playerOnTable.ChipAmount != 0)
            {
                return false;
            }

            playerOnTable.Player.TotalAmount -= TournamentConfig.ReBuyPrice;
            playerOnTable.ChipAmount = TournamentConfig.ReBuyAmount;
            playerOnTable.State = PlayerOnTableState.WaitingNextHandToStart;
            ReBuyNum++;

            return true;
        }

        public bool ReBuyCancelled(int playerId)
        {
            var result = RegisteredPlayers.TryGetValue(playerId, out var playerOnTable);
            if (!result || !TournamentConfig.ReBuy || playerOnTable.ChipAmount != 0)
            {
                return false;
            }
            
            var seat = playerOnTable.Seat;
            seat.EmptySeat();
            LeaveTournament(playerOnTable);
            playerOnTable.Seat.Table.InvokeStandFromSeat(playerOnTable, playerOnTable.Seat.Table.Id, true);
            
            //TODO if no more players are waiting cancel it...

            return true;

        }

        public int GetUserTableId(int userId)
        {
            var result = RegisteredPlayers.TryGetValue(userId, out var playerOnTable);

            if (!result)
            {
                return 0;
            }

            return playerOnTable.Seat?.Table?.Id ?? 0;
        }
    }
}