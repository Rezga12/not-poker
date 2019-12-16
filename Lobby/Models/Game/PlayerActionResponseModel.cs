using GameLogic.Enums;

namespace Lobby.Models.Game
{
    public class PlayerActionResponseModel
    {
        public int TableId { get; set; }
        public string SessionId { get; set; }
        public ActionType ActionType { get; set; }
        public int Amount { get; set; } 
    }
}