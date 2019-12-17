using GameLogic.Enums;

namespace Lobby.Models.Game.ActionTypes
{
    public class CallActionModel : ActionTypeModel
    {
        public int AmountToCall { get; set; }

        public CallActionModel()
        {
            ActionType = ActionType.Call;
        }
    }
}