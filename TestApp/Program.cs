using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using GameLogic.Tournament.Config;
using GameLogic.Tournament.Engine;
using Newtonsoft.Json.Linq;

namespace TestApp
{
    class Program
    {

        private static Dictionary<char, Rank> _ranks = new Dictionary<char, Rank>()
        {
            {'2', Rank.Two},
            {'3', Rank.Three},
            {'4', Rank.Four},
            {'5', Rank.Five},
            {'6', Rank.Six},
            {'7', Rank.Seven},
            {'8', Rank.Eight},
            {'9', Rank.Nine},
            {'T', Rank.Ten},
            {'J', Rank.Jack},
            {'Q', Rank.Queen},
            {'K', Rank.King},
            {'A', Rank.Ace},
        };
        
        private static Dictionary<char,Suit> _suits = new Dictionary<char, Suit>()
        {
            {'p', Suit.Diamonds},
            {'c', Suit.Hearts},
            {'o', Suit.Clubs},
            {'e', Suit.Spades},
        };
        
        private static List<int> CalculateStartingTableDistributions(int regPlayers, int playerPerTable)
        {
            var startingTablesNum =
                (int)Math.Ceiling((double) regPlayers / playerPerTable);
            var playersPerTableNum = regPlayers / startingTablesNum;
            var playersPerTableNumReminder = regPlayers % startingTablesNum;
            
            var result = new List<int>();
            while (startingTablesNum > 0)
            {
                result.Add(playersPerTableNum);
                if (playersPerTableNumReminder > 0)
                {
                    result[^1]++;
                    playersPerTableNumReminder--;
                }
                
                startingTablesNum--;
            }

            return result;
        }

        static async Task V()
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    Console.WriteLine(4);
                    Thread.Sleep(10);
                }
            });
        }

        static async Task Main(string[] args)
        {
            //var fileText = File.ReadAllText("C:/Users/BS-Dev/Desktop/poker 4/not-poker/Lobby/tournamentConfig.json");
            //var myJson = JObject.Parse(fileText);
            

            //var res = BaseTournament.GetTablePlayerIncrementList(new List<int>(){2,3,3,6},6);

            await V();
            
            for (int i=0;i<=100;i++)
            {
                Console.WriteLine(1);
                Thread.Sleep(10);
            }

            
        }

        private static void TestCombinations()
        {
                        string[] lines = System.IO.File.ReadAllLines(@"C:\Users\BS-Dev\Desktop\not-poker\TestApp\Tests\in1");
            var queue = new Queue<string>(lines);
            
            var myAnswers = new List<int>();
            
            List<int> answerLines = System.IO.File.ReadAllLines(@"C:\Users\BS-Dev\Desktop\not-poker\TestApp\Tests\out1")
                .Select(str => Int32.TryParse(str,out var i) ? i : -1)
                .ToList();

            int i = 0;
            int errorNum = 0;
            
            var watch = new System.Diagnostics.Stopwatch();
            watch.Start();
            
            while (queue.Count > 0)
            {
                var firstPlayerLine = queue.Dequeue();
                var secondPlayerLine = queue.Dequeue();
                var windowCardsLine = queue.Dequeue();
                
                var firstPlayerCards = GetCardListFromLine(firstPlayerLine);
                var secondPlayerCards = GetCardListFromLine(secondPlayerLine);
                var windowCards = GetCardListFromLine(windowCardsLine);
                
                var first = new CombinationContainer(windowCards,firstPlayerCards);
                var second = new CombinationContainer(windowCards,secondPlayerCards);

                var ans = 0;
                
                if (first > second)
                {
                    ans = 1;
                }else if (first == second)
                {
                    ans = 0;
                }
                else
                {
                    ans = 2;
                }

                if (ans != answerLines[i])
                {    
                    Console.WriteLine($"Error on line: {i}:");
                    
                    Console.WriteLine(firstPlayerLine);
                    Console.WriteLine(secondPlayerLine);
                    Console.WriteLine(windowCardsLine);

                    Console.WriteLine("tie breaker first: " + first.TieBreaker);
                    Console.WriteLine("tie breaker second: " + second.TieBreaker);
                    
                    Console.WriteLine($"-----------------------");
                    errorNum++;
                }

                i++;
            }
            
            watch.Stop();
            
            
            Console.WriteLine($"total error number: {errorNum} of {myAnswers.Count}");
            Console.WriteLine($"Elapsed Time: {(double) watch.ElapsedMilliseconds / 1000 }");
        }

        private static List<Card> GetCardListFromLine(string line)
        {
            var result = new List<Card>();
            var stringCardList = line.Split();

            foreach (var stringCard in stringCardList)
            {
                result.Add(new Card(_suits[stringCard[1]],_ranks[stringCard[0]]));
            }

            return result;
        }
    }
}