using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    public class NoLimitTexasHoldem : PokerGame
    {
        private new const int HoleCardCount = 2;
        private new const int DeckCardCount = 52;
            
        public NoLimitTexasHoldem(Stakes stakes, bool hasAntes, bool hasCap) 
            : base(stakes, hasAntes, hasCap)
        {
            base.HoleCardCount = HoleCardCount;
            base.DeckCardCount = DeckCardCount;
        }
    }
}
