using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Timers;
using GameLogic.Enums;
using GameLogic.Tournament.Engine;

namespace GameLogic.Table
{
    public class TournamentTable : TableBase
    {
        private Random _random;
        public int StartingChipAmount { get; set; }

        public BaseTournament Tournament { get; set; }

        private Timer _reBuyTimer;
        private Stopwatch _reBuyStopwatch;

        public bool ReBuyState { get; set; }
        
        public TournamentTable(int id, string name, PokerGame gameType, int maxSeats, BaseTournament tournament) : base(id, name, gameType, maxSeats)
        {
            Tournament = tournament;
            _random = new Random();
            StartingChipAmount = tournament.TournamentConfig.StartingChips;
            HasAntes = true;

            MainTimer.Elapsed += (sender, args) =>
            {
                PrepareForNextHand();
            };
            
            _reBuyTimer = new Timer()
            {
                Interval = Tournament.TournamentConfig.ReBuyTime == 0 ? 100 : Tournament.TournamentConfig.ReBuyTime,
                AutoReset = false,
            };
            _reBuyTimer.Elapsed += (sender, args) => ReBuyTimeElapsedHandler();
            
            _reBuyStopwatch = new Stopwatch();
        }

        public void PrepareForNextHand()
        {
            CurrentHand?.Finish();
            CurrentHand = null;
            // If Some Players Lost
            var looserPlayersCount = Seats.Count(s => s.Status == SeatState.IsOccupied &&
                                                      s.PlayerOnTable.State == PlayerOnTableState.SittingOut &&
                                                      s.PlayerOnTable.ChipAmount <= 0);
            
            if (looserPlayersCount > 0 && Tournament.TournamentConfig.ReBuy)
            {
                Console.WriteLine("Looser Players Count > 0");
                ReBuyState = true;
                _reBuyTimer.Start();
                _reBuyStopwatch.Start();
                InvokeTableUpdateHandler();
            }
            else
            {
                Console.WriteLine("Looser Players Count <= 0");
                Tournament.TableHandFinished(this);
            }
        }

        // TODO impl rebuy time elapsed
        public void ReBuyTimeElapsedHandler()
        {
            Console.WriteLine("Time Elapsed");
            _reBuyStopwatch.Reset();
            ReBuyState = false;
            InvokeTableUpdateHandler();
            Tournament.TableHandFinished(this);
        }

        public override void PlayerOccupiedSeatHandler()
        {
            // DO NOTHING
        }

        public void ClearLooserPlayers()
        {
            SitOutPlayersMap((playerOnTable) => {

                if (playerOnTable.ChipAmount == 0)
                {
                    var seat = playerOnTable.Seat;
                    seat.EmptySeat();
                    Tournament.LeaveTournament(playerOnTable);
                    InvokeStandFromSeat(playerOnTable, playerOnTable.Seat.Table.Id, true);

                    playerOnTable.Seat = null;
                }
                else
                {
                    playerOnTable.State = PlayerOnTableState.Playing;
                    playerOnTable.LeaveTableNextHand = false;
                    playerOnTable.AwayFromKeyboard = false;
                    playerOnTable.Disconnected = false;
                }
            });
        }

        public override void RunIfPossible()
        {
            if (GetReadyPlayerCount() > 1)
            {
                Console.WriteLine("Running new hand... ");
                Run();
            }
            else
            {
                Console.WriteLine("Not available to run.");
                TableState = TableState.WaitingGame;
                InvokeTableUpdateHandler();
            }
        }

        public override Stakes GetStakes()
        {
            return Tournament.BlindStructure.GetCurrentStakes();
        }

        public void SeatPlayers(List<PlayerOnTable> registeredPlayersValues)
        {
            var playerList = registeredPlayersValues.OrderBy(x => _random.Next()).ToList();

            for (var i=0;i<playerList.Count;i++)
            {
                var playerOnTable = playerList[i];
                Seats[i].ReserveSeat(playerOnTable.Player);
                Seats[i].SitPlayer(playerOnTable);
                playerOnTable.AddSeat(Seats[i]);
                playerOnTable.Player.PlayerOnTables.Add(playerOnTable);
            }
        }

        public void ClearTable()
        {
            foreach (var seat in Seats)
            {
                if (seat.Status == SeatState.IsOccupied)
                {
                    var playerOnTable = seat.PlayerOnTable;
                    Tournament.LeaveTournament(playerOnTable);
                    seat.EmptySeat();
                    InvokeStandFromSeat(playerOnTable, Id, true);
                }
            }
        }

        public PlayerOnTable GetRandomPlayer()
        {
            var players = Seats.Where(s => s.Status == SeatState.IsOccupied).Select(s => s.PlayerOnTable).ToList();
            var random = _random.Next(0, players.Count);
            return players[random];
        }

        public Seat GetRandomEmptySeat()
        {
            var seats = Seats.Where(s => s.Status == SeatState.IsEmpty).ToList();
            if (seats.Count == 0)
            {
                return null;
            }
            
            var random = _random.Next(0, seats.Count);
            return seats[random];
        }

        public override long GetRemainingBreakTime()
        {
            return Tournament.BreakStructure.GetRemainingTime();
        }

        public override long GetReBuyTime()
        {
            return Tournament.TournamentConfig.ReBuyTime - _reBuyStopwatch.ElapsedMilliseconds;
        }
    }
}