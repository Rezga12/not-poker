using GameLogic.Enums;

namespace Lobby.Models.Game
{
    public class PlayerActionModel
    {
        public int ActorSeatNumber { get; set; }
        public ActionType ActionType { get; set; }
    }
}