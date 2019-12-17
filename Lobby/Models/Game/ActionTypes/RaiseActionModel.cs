using GameLogic.Enums;

namespace Lobby.Models.Game.ActionTypes
{
    public class RaiseActionModel : ActionTypeModel
    {
        public int MinAmount { get; set; }
        public int MaxAmount { get; set; }

        public RaiseActionModel()
        {
            ActionType = ActionType.Raise;
        }
    }
}