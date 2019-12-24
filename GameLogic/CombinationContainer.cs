using System;
using System.Collections.Generic;
using System.Linq;
using GameLogic.Enums;

namespace GameLogic
{
    public class CombinationContainer : IComparable<CombinationContainer>
    {
        private List<Card> FullCards;
        private List<int> RankCounter;
        private List<int> SuitCounter;

        public List<Card> HighestCombination { get; set; }
        
        public Combination Combination { get; set; }
        public int TieBreaker { get; set; }
        
        private const int FourOfAKind = 4;
        private const int ThreeOfAKind = 3;
        private const int TwoOfAKind = 2;
        private const int FullHouse = 1;
        
        public CombinationContainer(List<Card> windowCards, List<Card> holeCards)
        {    
            HighestCombination = new List<Card>();
            Combination = Combination.None;
            
            FullCards = new List<Card>();
            FullCards.AddRange(windowCards);
            FullCards.AddRange(holeCards);
            
            FullCards.Sort();

            RankCounter = new int[Enum.GetNames(typeof(Rank)).Length - 1].ToList();
            SuitCounter = new int[Enum.GetNames(typeof(Suit)).Length - 1].ToList();

            foreach (var card in FullCards)
            {
                var rankIndex = (int) card.Rank - 1;
                var suitIndex = (int) card.Suit - 1;

                RankCounter[rankIndex]++;
                SuitCounter[suitIndex]++;
            }

            if (IsFlush(out var flushCards))
            {
                if (IsStraight(out var straightFlushCards, flushCards))
                {
                    HighestCombination = TakeHighestFive(straightFlushCards);
                    Combination = Combination.StraightFlush;
                    TieBreaker = (int) HighestCombination.Last().Rank;
                }
                else
                {
                    HighestCombination = TakeHighestFive(flushCards);
                    Combination = Combination.Flush;
                    TieBreaker = HighestCombination.Select((card, index) => (int) card.Rank * (int) Math.Pow(14, index)).Sum();
                }
            }
            else
            {
                if (IsStraight(out var combination))
                {
                    HighestCombination = TakeHighestFive(combination);
                    Combination = Combination.Straight;
                    TieBreaker = (int) HighestCombination.Last().Rank;
                }
                else if(IsSameKind(4, out combination, out var tiebreaker))
                {
                    HighestCombination = combination;
                    Combination = Combination.FourOfAKind;
                    TieBreaker = tiebreaker;
                }
                else if(IsFullHouse(out combination, out tiebreaker))
                {
                    HighestCombination = TakeHighestFive(combination);
                    Combination = Combination.FullHouse;
                    TieBreaker = tiebreaker;
                }
                else if(IsSameKind(3, out combination, out tiebreaker))
                {
                    HighestCombination = combination;
                    Combination = Combination.ThreeOfAKind;
                    TieBreaker = tiebreaker;
                }
                else if(IsTwoPair(out combination, out tiebreaker))
                {
                    HighestCombination = TakeHighestFive(combination);
                    Combination = Combination.TwoPair;
                    TieBreaker = tiebreaker;
                }
                else if (IsSameKind(2, out combination, out tiebreaker))
                {
                    HighestCombination = combination;
                    Combination = Combination.OnePair;
                    TieBreaker = tiebreaker;
                }
                else
                {
                    HighestCombination = FullCards.Skip(2).ToList();
                    Combination = Combination.HighCard;
                    TieBreaker = HighestCombination.Select((card, index) => (int) card.Rank * (int) Math.Pow(14, index)).Sum();
                }
            }
        }

        public bool IsStraight(out List<Card> possibleStraight, List<Card> toCheck = null)
        {
            toCheck ??= FullCards;
            possibleStraight = new List<Card> {toCheck[0]};

            foreach (var card in toCheck)
            {
                var lastRankNum = (int) possibleStraight.Last().Rank;
                var currentRankNum = (int) card.Rank;

                if (lastRankNum + 1 != currentRankNum && lastRankNum != currentRankNum)
                {
                    if (possibleStraight.Count >= 4)
                    {
                        break;
                    }
                    
                    possibleStraight.Clear();
                }

                if (lastRankNum != currentRankNum)
                {
                    possibleStraight.Add(card);
                }
            }

            if (possibleStraight.Count == 4  && possibleStraight.First().Rank == Rank.Two && toCheck.Last().Rank == Rank.Ace)
            {
                possibleStraight.Insert(0,toCheck.Last());
            }

            return possibleStraight.Count >= 5;
        }

        public bool IsFlush(out List<Card> possibleFlush)
        {
            var result = false;
            possibleFlush = new List<Card>();

            var flushIndex = SuitCounter.Select((suitNum, index) => suitNum >= 5 ? index : -1)
                                        .Where(item => item != -1)
                                        .DefaultIfEmpty(-1)
                                        .First();

            var flushSuit = (Suit) (flushIndex + 1);

            if (flushSuit != Suit.None)
            {
                possibleFlush = FullCards.Where(card => card.Suit == flushSuit).ToList();
                result = true;
            }

            return result;
        }

        public bool IsSameKind(int number, out List<Card> possibleSameKind, out int tiebreaker)
        {
            var result = false;
            possibleSameKind = new List<Card>();
            var kindCounts = GetSameKindIndices(out var suits);
            tiebreaker = 0;

            if (kindCounts.Contains(number))
            {
                var sameKindRank = suits[kindCounts.IndexOf(number)];
                possibleSameKind = FullCards.Where(card => card.Rank == sameKindRank).ToList();
                var fillCards = FullCards.Where(card => card.Rank != sameKindRank).TakeLast(5 - possibleSameKind.Count).ToList();
                possibleSameKind.AddRange(fillCards);

                tiebreaker = (int) sameKindRank * (int) Math.Pow(14,fillCards.Count) + fillCards.Select((card, index) => (int) card.Rank * (int) Math.Pow(14, index)).Sum();

                result = true;
            }

            return result;
        }

        public bool IsFullHouse(out List<Card> possibleSameKind, out int tiebreaker)
        {
            var result = false;
            possibleSameKind = new List<Card>();
            var kindCounts = GetSameKindIndices(out var ranks);
            tiebreaker = 0;

            if (kindCounts.Contains(3) && kindCounts.Contains(2) || kindCounts.Count(count => count == 3) == 2)
            {
                var setRank = ranks[kindCounts.LastIndexOf(3)];
                var pairRank = kindCounts.Contains(2) ? ranks[kindCounts.LastIndexOf(2)] : ranks[kindCounts.IndexOf(3)];

                possibleSameKind = FullCards.Where(card => card.Rank == setRank || card.Rank == pairRank).ToList();

                tiebreaker = (int) setRank * 14 + (int) pairRank; 

                result = true;
            }

            return result;
        }

        public bool IsTwoPair(out List<Card> possibleTwoPair, out int tiebreaker)
        {
            var result = false;
            possibleTwoPair = new List<Card>();
            var kindCounts = GetSameKindIndices(out var ranks);
            tiebreaker = 0;

            if (kindCounts.Count(count => count == 2) >= 2)
            {
                var lastIndex = kindCounts.LastIndexOf(2);
                var firstRank = ranks[lastIndex];
                var secondRank = ranks[kindCounts.Select((count, index) => count == 2 && index != lastIndex ? index : -1).Last(e => e != -1)];

                possibleTwoPair = FullCards.Where(card => card.Rank == firstRank || card.Rank == secondRank).ToList();
                var fillCards = FullCards.Where(card => card.Rank != firstRank && card.Rank != secondRank).TakeLast(5 - possibleTwoPair.Count).ToList();
                
                possibleTwoPair.AddRange(fillCards);

                tiebreaker = (int) firstRank * 14 * 14 + (int) secondRank * 14 + fillCards.Sum(card => (int) card.Rank);

                result = true;
            }

            return result;
        }

        public List<int> GetSameKindIndices(out List<Rank> ranks)
        {
            ranks = RankCounter.Select((count, index) => count >= 2 ? (Rank) (index + 1) : Rank.None)
                .Where(suit => suit != Rank.None)
                .ToList();

            return RankCounter.Where(count => count >= 2).ToList();
        }

        private static List<Card> TakeHighestFive(List<Card> cards)
        {
            return cards.Skip(cards.Count - 5).ToList();
        }


        public static bool operator <(CombinationContainer a, CombinationContainer b)
        {
            if (a.Combination < b.Combination)
            {
                return true;
            }

            if (a.Combination > b.Combination)
            {
                return false;
            }

            return a.TieBreaker < b.TieBreaker;
        }

        public static bool operator >(CombinationContainer a, CombinationContainer b)
        {
            if (a.Combination > b.Combination)
            {
                return true;
            }

            if (a.Combination < b.Combination)
            {
                return false;
            }

            return a.TieBreaker > b.TieBreaker;
        }

        public static bool operator ==(CombinationContainer a, CombinationContainer b)
        {
            return a?.Combination == b?.Combination && a?.TieBreaker == b?.TieBreaker;
        }

        public static bool operator !=(CombinationContainer a, CombinationContainer b)
        {
            return !(a == b);
        }

        public int CompareTo(CombinationContainer other)
        {
            if (this > other)
            {
                return 1;
            }

            if (this < other)
            {
                return -1;
            }

            return 0;
        }
    }
}