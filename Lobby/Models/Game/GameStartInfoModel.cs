using System.Collections.Generic;
using Lobby.Models.Betting;

namespace Lobby.Models.Game
{
    public class GameStartInfoModel
    {
        public int DealerSeatNumber { get; set; }

        public List<SeatBetModel> Bets { get; set; }
        
        
    }
}