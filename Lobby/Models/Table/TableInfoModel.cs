using System.Collections.Generic;
using GameLogic.Enums;
using Lobby.Models.Game;

namespace Lobby.Models.Table
{
    public class TableInfoModel
    {
        public bool IsBreak { get; set; }
        public bool IsSitting { get; set; }
        
        public bool IsReserving { get; set; }
        
        public int Id { get; set; }
        
        public string Name { get; set; }

        public SeatInfoModel[] Seats { get; set; }

        public List<int> Pots { get; set; }

        public int Rake { get; set; }

        public BettingRound BettingRound { get; set; }

        public List<CardModel> WindowCards { get; set; }

        public int PlayerToActSeatNumber { get; set; }

        public int BigBlindAMount { get; set; }

        public int SmallBlindAmount { get; set; }

        public bool IsEarlyShowdown { get; set; }
        public bool IsUserTurn { get; set; }

        public long TimeToAct { get; set; }

        public long MaxTimeToAct { get; set; }
        
        public bool IsPlayerSittingOut { get; set; }
        public List<string> Winners { get; set; }
        public Combination Combination { get; set; }

        public int NumPlayers { get; set; }
        
        public int MinBuyIn { get; set; }
        public int MaxBuyIn { get; set; }

        public int MaxStack { get; set; }
        public int MinStack { get; set; }

        public long BreakTimeRemaining { get; set; }
        public bool IsAddOnPossible { get; set; }

        public long ReBuyTime { get; set; }
        public bool ReBuy { get; set; }
        public bool IsUserReBuy { get; set; }
    }
}