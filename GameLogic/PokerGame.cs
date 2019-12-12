using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;

namespace GameLogic
{
    public abstract class PokerGame
    {
        public Stakes Stakes { get; }
        
        public bool HasAntes { get; }

        public BettingRound CurrentBettingRound { get; set; }

        public bool HasCap { get; }

        public int HoleCardCount { get; protected set; }

        public int DeckCardCount { get; protected set; }

        protected PokerGame(Stakes stakes, bool hasAntes, bool hasCap)
        {
            Stakes = stakes;
            HasAntes = hasAntes;
            HasCap = hasCap;
            CurrentBettingRound = BettingRound.None;
        }

        public void StartNextRound()
        {
            CurrentBettingRound = CurrentBettingRound.Next();
        }

        public virtual bool AvailableToStart(CashTable table)
        {
            bool result = false;
            
            return result;
        }
    }
}