using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;
using GameLogic.Table;

namespace GameLogic
{
    public abstract class PokerGame
    {
        public const int FlopCardNum = 3; 
        public const int TurnCardNum = 1; 
        public const int RiverCardNum = 1; 
        public Stakes Stakes { get; }
        
        public bool HasAntes { get; }

        public BettingRound CurrentBettingRound { get; set; }

        public bool HasCap { get; }

        public int HoleCardCount { get; protected set; }

        public int DeckCardCount { get; protected set; }
        
        
        public Deck Deck { get; set; }

        public List<Card> WindowCards { get; set; }

        protected PokerGame(Stakes stakes, bool hasAntes, bool hasCap)
        {
            Stakes = stakes;
            HasAntes = hasAntes;
            HasCap = hasCap;
            CurrentBettingRound = BettingRound.None; 
            WindowCards = new List<Card>();
            Deck = new Deck();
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

        public void ShuffleDeck()
        {
            Deck.Shuffle();
        }

        public Card GetNextCard()
        {
            return Deck.TakeCard();
        }

        public void DealWindowCards()
        {
            switch (CurrentBettingRound)
            {
                case BettingRound.Flop:
                    PutWindowCard(FlopCardNum);
                    break;
                case BettingRound.Turn:
                    PutWindowCard(TurnCardNum);
                    break;    
                case BettingRound.River:
                    PutWindowCard(RiverCardNum);
                    break;
                default:
                    break;
            }
        }

        private void PutWindowCard(int cardNum)
        {
            for (int i=0;i<cardNum;i++)
            {
                WindowCards.Add(Deck.TakeCard());
            }
            
            
        }
        
    }
}