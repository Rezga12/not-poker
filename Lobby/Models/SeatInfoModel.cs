

using GameLogic.Enums;

namespace Lobby.Models
{
    public class SeatInfoModel
    {
        public SeatStatus Status { get; set; }

        public PlayerInfoModel Player { get; set; }

        public int Number { get; set; }
    }
}