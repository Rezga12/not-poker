using GameLogic.Enums;

namespace Lobby.Models.Game.ActionTypes
{
    public class BetActionModel : ActionTypeModel
    {
        public BetActionModel()
        {
            ActionType = ActionType.Bet;
        }
        
        public int MinAmount{ get; set; }
        public int MaxAmount { get; set; }
    }
}