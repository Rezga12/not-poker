using System;
using System.Collections.Generic;
using System.Linq;
using GameLogic.Enums;

namespace GameLogic
{
    public class CombinationContainer
    {
        private List<Card> FullCards;
        private List<int> RankCounter;
        private List<int> SuitCounter;
        
        public CombinationContainer(List<Card> windowCards, List<Card> holeCards)
        {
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
            
        }

        public bool IsStraight(out List<Card> possibleStraight)
        {    
            possibleStraight = new List<Card>();
            possibleStraight.Add(FullCards[0]);
            
            foreach (var card in FullCards)
            {
                var lastRankNum = (int) possibleStraight.Last().Rank;
                var currentRankNum = (int) card.Rank;
                
                Console.WriteLine($"{lastRankNum} {currentRankNum}");
                
                
                if (lastRankNum + 1 != currentRankNum && lastRankNum != currentRankNum)
                {
                    if (possibleStraight.Count >= 5)
                    {
                        break;
                    }
                    
                    possibleStraight.Clear();
                }

                if (lastRankNum != currentRankNum)
                {
                    possibleStraight.Add(card);
                }
                
                Console.WriteLine($"possible count: {possibleStraight.Count}");
            }

            return possibleStraight.Count >= 5;
        }
    }
}