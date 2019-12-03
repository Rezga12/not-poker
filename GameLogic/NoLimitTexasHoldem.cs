using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    class NoLimitTexasHoldem : PokerGame
    {
        public NoLimitTexasHoldem(Stakes stakes, bool hasAntes, bool hasCap) 
            : base(stakes, hasAntes, hasCap)
        {

        }
    }
}
