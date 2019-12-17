using GameLogic.Enums;

namespace Lobby.Models.Game.ActionTypes
{
    public class CheckActionModel : ActionTypeModel
    {
        public CheckActionModel()
        {
            ActionType = ActionType.Check;
        }
    }
}