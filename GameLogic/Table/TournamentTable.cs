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

        public int MaxStack { get; set; }
        public int MinStack { get; set; }
        
        public TournamentTable(int id, string name, PokerGame gameType, int maxSeats, BaseTournament tournament) : base(id, name, gameType, maxSeats)
        {
            Tournament = tournament;
            _random = new Random();
            StartingChipAmount = tournament.TournamentConfig.StartingChips;
            HasAntes = true;
            
            MainTimer.Elapsed += (sender, args) => RunIfPossible();
        }

        public override void PlayerOccupiedSeatHandler()
        {
            // DO NOTHING
        }

        private void LeaveTournament(Player player)
        {
                        
        }

        public override void RunIfPossible()
        {
            Console.WriteLine("Run IF Possible");
            CurrentHand?.Finish();
            CurrentHand = null;
            SitOutPlayersMap((playerOnTable) => {

                if (playerOnTable.ChipAmount == 0)
                {
                    var seat = playerOnTable.Seat;
                    seat.EmptySeat();
                    // TODO implement losing the tournament
                    Tournament.LeaveTournament(playerOnTable.Player);
                    InvokeStandFromSeat(playerOnTable);
                }
                else
                {
                    playerOnTable.State = PlayerOnTableState.Playing;
                    playerOnTable.LeaveTableNextHand = false;
                    playerOnTable.AwayFromKeyboard = false;
                }

            });

            if (GetReadyPlayerCount() > 1)
            {
                Console.WriteLine("Available");
                Run();
            }
            else
            {
                Console.WriteLine("Not available");
                TableState = TableState.WaitingGame;
                InvokeTableUpdateHandler();
            }
        }

        public override Stakes GetStakes()
        {
            return Tournament.BlindStructure.GetCurrentStakes();
        }

        public void SeatPlayers(List<Player> registeredPlayersValues)
        {
            //Randomize Player List
            var playerList = registeredPlayersValues.OrderBy(x => _random.Next()).ToList();

            for (var i=0;i<playerList.Count;i++)
            {
                var player = playerList[i];
                Seats[i].ReserveSeat(player);
                player.TakeSeat(Seats[i], StartingChipAmount);
            }
            
            
        }
    }
}