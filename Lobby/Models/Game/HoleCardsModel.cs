using System.Collections.Generic;
using GameLogic.Enums;

namespace Lobby.Models.Game
{
    public class HoleCardsModel
    {
        public List<CardModel> Cards { get; set; }
        public int SeatNumber { get; set; }

        public HoleCardsModel(int numCards, int seatNumber)
        {
            Cards = new List<CardModel>();
            SeatNumber = seatNumber;
            
            for (int i=0; i<numCards; i++)
            {
                Cards.Add(new CardModel()
                {
                    Rank = Rank.None,
                    Suit = Suit.None,
                });
            }
        }
    }
}