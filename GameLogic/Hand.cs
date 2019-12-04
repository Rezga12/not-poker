using System;
using GameLogic.Enums;

namespace GameLogic
{
    public class Hand
    {
        public event EventHandler OnHandFinished;

        //public bool Is { get; set; }

        public PlayerOnTable Dealer { get; set; }

        public Deck Deck { get; set; }
        
        public CashTable Table { get; }
        
        public PokerGame PokerGame { get; }

        public Hand(CashTable table, PokerGame pokerGame)
        {
            Table = table;
            PokerGame = pokerGame;
            Deck = new Deck(pokerGame);
        }

        public void Play()
        {
            DefineDealer();
            
            if (PokerGame.HasAntes)
            {
                PostAntes();
            }

            PostBlinds();
            DealHoleCards();
        }

        public void DefineDealer()
        {
            if (Dealer is null)
            {
                
            }
            else
            {
                
            }
        }

        public void PostBlinds()
        {
            
        }

        public void PostAntes()
        {
            Console.WriteLine("Antes Posted");
        }

        public void DealHoleCards()
        {
            
            Console.WriteLine(PokerGame.HoleCardCount);
        }
    }
}