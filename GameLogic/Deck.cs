using System;
using System.Collections.Generic;
using System.Linq;
using GameLogic.Enums;

namespace GameLogic
{
    public class Deck
    {
        public List<Card> Cards { get; set; }
        
        public Deck(PokerGame pokerGame)
        {
            Cards = new List<Card>();
            Reset();
        }

        private void Reset()
        {
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {   
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    if (rank != Rank.None && suit != Suit.None)
                    {
                        var card = new Card(suit,rank);
                        Cards.Add(card);
                    }
                }
            }
        }

        public void Shuffle()
        {
            Cards = Cards.OrderBy(card => Guid.NewGuid()).ToList();
            foreach (var c in Cards)
            {
                Console.WriteLine($"{c.Rank} {c.Suit}");
            }
        }

        public Card TakeCard()
        {
            var card = Cards.LastOrDefault();
            Cards.Remove(card);

            return card;
        }

        public IEnumerable<Card> TakeCards(int numberOfCards)
        {
            var cards = Cards.Take(numberOfCards);

            var takeCards = cards as Card[] ?? cards.ToArray();
            Cards.RemoveAll(takeCards.Contains);

            return takeCards;
        }
    }
}