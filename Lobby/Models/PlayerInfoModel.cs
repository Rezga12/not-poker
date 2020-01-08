using System.Collections.Generic;
using GameLogic.Enums;
using Lobby.Models.Game;

namespace Lobby.Models
{
    public class PlayerInfoModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ChipAmount { get; set; }
        public int BetAmount { get; set; }
        public List<CardModel> HoleCards { get; set; } = new List<CardModel>();
        public PlayerOnTableState PlayerState { get; set; }
        public PlayerGameState GameState { get; set; }
        public Combination Combination { get; set; }
    }
}