using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    public abstract class PokerGame
    {
        public Stakes Stakes { get; }
        
        public bool HasAntes { get; }

        public bool HasCap { get; }

        public int HoleCardCount { get; protected set; }

        public int DeckCardCount { get; protected set; }

        protected PokerGame(Stakes stakes, bool hasAntes, bool hasCap)
        {
            Stakes = stakes;
            HasAntes = hasAntes;
            HasCap = hasCap;
        }

        public virtual bool AvailableToStart(CashTable table)
        {
            bool result = false;
            
            return result;
        }
    }
}