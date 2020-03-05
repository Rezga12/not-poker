using System;
using System.Collections.Generic;
using System.Linq;

namespace GameLogic.Table
{
    public class TournamentTable : TableBase
    {
        private Random _random;
        public int StartingChipAmount { get; set; }
        
        public int MaxStack { get; set; }
        public int MinStack { get; set; }
        
        public TournamentTable(int id, string name, PokerGame gameType, int maxSeats, int startingChipAmount) : base(id, name, gameType, maxSeats)
        {
            _random = new Random();
            StartingChipAmount = startingChipAmount;
        }

        public override void PlayerOccupiedSeatHandler()
        {
            Console.WriteLine("sitting one player");
        }

        public override void RunIfPossible()
        {
            throw new NotImplementedException();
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