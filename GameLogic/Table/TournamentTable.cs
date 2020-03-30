using System;
using System.Collections.Generic;
using System.Linq;
using GameLogic.Enums;
using GameLogic.Tournament.Engine;

namespace GameLogic.Table
{
    public class TournamentTable : TableBase
    {
        private Random _random;
        public int StartingChipAmount { get; set; }

        public BaseTournament Tournament { get; set; }
        
        public TournamentTable(int id, string name, PokerGame gameType, int maxSeats, BaseTournament tournament) : base(id, name, gameType, maxSeats)
        {
            Tournament = tournament;
            _random = new Random();
            StartingChipAmount = tournament.TournamentConfig.StartingChips;
            HasAntes = true;

            MainTimer.Elapsed += (sender, args) => { Tournament.TableHandFinished(this); };
        }

        public override void PlayerOccupiedSeatHandler()
        {
            // DO NOTHING
        }

        public void ClearLooserPlayers()
        {
            CurrentHand?.Finish();
            CurrentHand = null;
            SitOutPlayersMap((playerOnTable) => {

                if (playerOnTable.ChipAmount == 0)
                {
                    var seat = playerOnTable.Seat;
                    seat.EmptySeat();
                    // TODO implement losing the tournament
                    Tournament.LeaveTournament(playerOnTable);
                    InvokeStandFromSeat(playerOnTable, playerOnTable.Seat.Table.Id);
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
                    InvokeStandFromSeat(playerOnTable, Id);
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
    }
}