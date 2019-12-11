

using GameLogic.Enums;

namespace Lobby.Models
{
    public class SeatInfoModel
    {
        public SeatState Status { get; set; }

        public PlayerInfoModel Player { get; set; }

        public int Number { get; set; }

        public bool IsDealer { get; set; }
    }
}