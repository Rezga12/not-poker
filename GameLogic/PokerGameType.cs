using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    public abstract class PokerGameType
    {
        public Stakes Stakes { get; }

        public bool HasAntes { get; }

        public bool HasCap { get; }

        protected PokerGameType(Stakes stakes, bool hasAntes, bool hasCap)
        {
            Stakes = stakes;
            HasAntes = hasAntes;
            HasCap = hasCap;
        }
    }
}
