using GameLogic.Enums;

namespace Lobby.Models.Game.ActionTypes
{
    public class FoldActionModel : ActionTypeModel
    {
        public FoldActionModel()
        {
            ActionType = ActionType.Fold;
        }
    }
}