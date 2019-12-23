using System;
using System.Runtime.CompilerServices;
using GameLogic.Enums;

namespace GameLogic
{
    public class Card : IComparable<Card>
    {
        public Suit Suit { get; set; }
        public Rank Rank { get; set; }

        public Card()
        {
            Suit = Suit.None;
            Rank = Rank.None;
        }
        
        public Card(Suit suit, Rank rank)
        {
            Suit = suit;
            Rank = rank;
        }

        public static bool operator ==(Card a, Card b)
        {    
            return a?.Rank == b?.Rank && a?.Suit == b?.Suit;
        }
        
        public static bool operator !=(Card a, Card b)
        {    
            return a?.Rank != b?.Rank || a?.Suit != b?.Suit;
        }

        public static bool operator <(Card a, Card b)
        {
            if (a?.Rank < b?.Rank)
            {
                return true;
            }
            
            if (a?.Rank > b?.Rank)
            {
                return false;
            }

            return a?.Suit < b?.Suit;
        }

        public static bool operator >(Card a, Card b)
        {
            if (a?.Rank > b?.Rank)
            {
                return true;
            }
            
            if (a?.Rank < b?.Rank)
            {
                return false;
            }

            return a?.Suit > b?.Suit;
        }

        public static bool operator <=(Card a, Card b)
        {
            return a < b || a == b;
        }

        public static bool operator >=(Card a, Card b)
        {
            return a > b || a == b;
        }

        public int CompareTo(Card other)
        {
            if (Rank < other.Rank)
            {
                return -1;
            }
            
            if (Rank > other.Rank)
            {
                return 1;
            }

            return 0;
        }
    }
}