using System.Collections.Generic;
using GameLogic.Enums;

namespace Lobby.Models.Game
{
    public class PlayerActionNotificationModel
    {
        public List<ActionType> AvailableActions { get; set; } = new List<ActionType>();
        public int AmountToCall { get; set; }
    }
}