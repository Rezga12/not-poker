using System.Collections.Generic;
using GameLogic.Enums;
using Lobby.Models.Game.ActionTypes;

namespace Lobby.Models.Game
{
    public class PlayerActionNotificationModel
    {
        public int ChipAmount { get; set; }
        public long TimeToAct { get; set; }
        public FoldActionModel FoldActionModel { get; set; }
        public CheckActionModel CheckActionModel { get; set; }
        public CallActionModel CallActionModel { get; set; }
        public BetActionModel BetActionModel { get; set; }
        public RaiseActionModel RaiseActionModel { get; set; }

        public bool MuckQuestion { get; set; }
    }
}