using System;
using System.Collections.Generic;
using GameLogic;
using GameLogic.Enums;

namespace TestApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Deck deck = new Deck();
            
            deck.Shuffle();
            
            deck.Cards.Sort();

            var cards = new List<Card>()
            {
                new Card(Suit.Clubs,Rank.Eight),
                new Card(Suit.Clubs,Rank.Five),
                new Card(Suit.Clubs,Rank.Nine),
                new Card(Suit.Clubs,Rank.Ace),
                new Card(Suit.Clubs,Rank.Six),
                new Card(Suit.Clubs,Rank.Queen),
                new Card(Suit.Clubs,Rank.Seven),
            };
            
            var comb = new CombinationContainer(cards, new List<Card>());
            
            Console.WriteLine(comb.IsStraight(out var list));

            foreach (var l in list)
            {
                Console.WriteLine(l.Rank);
            }
        }
    }
}