using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using Lobby.Models;
using Lobby.Models.Betting;
using Lobby.Models.Game;

namespace Lobby.Communication
{
    public class ResponseGenerator
    {
        public static PlayerInfoModel GetPlayerInfoModel(PlayerOnTable playerOnTable)
        {
            var result = new PlayerInfoModel()
            {    
                Id = playerOnTable.Player.Id,
                Name = playerOnTable.Player.Nickname,
                BetAmount = playerOnTable.CurrentRoundBetAmount,
                ChipAmount = playerOnTable.ChipAmount,
            };

            return result;
        }

        public static SeatInfoModel GetSeatInfoModel(Seat seat)
        {
            var result = new SeatInfoModel()
            {
                Status = seat.Status,
                Number = seat.Number,
                Player = new PlayerInfoModel(),
                IsDealer = seat.IsDealer
            };

            if (seat.Status == SeatState.IsOccupied)
            {
                result.Player = GetPlayerInfoModel(seat.PlayerOnTable);
            }

            return result;
        }

        public static TableInfoModel GetTableInfoModel(CashTable table)
        {
            var result = new TableInfoModel()
            {    
                Id = table.Id,
                Name = table.Name,
                Seats = table.Seats.ToList().Select(GetSeatInfoModel).ToArray(),
                IsEmpty = table.IsEmpty,
                IsFull = table.IsFull,
                MaxBuyIn = table.MaxBuyIn,
                MinBuyIn = table.MinBuyIn,
            };

            return result;
        }

        public static GameStartInfoModel GetGameStartInfoModel(Hand hand)
        {
            var result = new GameStartInfoModel()
            {
                DealerSeatNumber = hand.Dealer.Seat.Number,
                Bets = new List<SeatBetModel>()
            };

            foreach (var player in hand.ActivePlayers)
            {
                var betModel = new SeatBetModel()
                {
                    BetAmount = player.CurrentRoundBetAmount,
                    SeatNumber = player.Seat.Number,
                };
                result.Bets.Add(betModel);
            }

            return result;
        }
        
        public static List<HoleCardsModel> GetHiddenDeliveredCards(CashTable table)
        {
            var result = new List<HoleCardsModel>();
            var nextPlayer = table.GetFirstReadyPlayer();
            var firstPlayerSeatNumber = nextPlayer.Seat.Number;

            do
            {    
                var cardsModel = new HoleCardsModel(table.PokerGame.HoleCardCount,nextPlayer.Seat.Number);
                result.Add(cardsModel);
                nextPlayer = table.GetNextPlayer(nextPlayer.Seat);
            } while (firstPlayerSeatNumber != nextPlayer.Seat.Number);

            return result;
        }

        public static List<HoleCardsModel> GetDeliveredCards(PlayerOnTable playerOnTable)
        {    
            var result = new List<HoleCardsModel>();
            var table = playerOnTable.Seat.Table;

            var nextPlayer = table.GetNextReadyPlayer(table.GetFirstPlayer().Seat);
            var firstPlayerSeatNumber = nextPlayer.Seat.Number;

            do
            {    
                var cardsModel = new HoleCardsModel(table.PokerGame.HoleCardCount,nextPlayer.Seat.Number);

                if (nextPlayer.Player.Id == playerOnTable.Player.Id)
                {
                    for (int i=0;i<nextPlayer.HoleCards.Count;i++)
                    {
                        cardsModel.Cards[i].Rank = nextPlayer.HoleCards[i].Rank;
                        cardsModel.Cards[i].Suit = nextPlayer.HoleCards[i].Suit;
                    }
                }
                
                result.Add(cardsModel);
            } while (firstPlayerSeatNumber != nextPlayer.Seat.Number);

            return result;
        }   
    }
}
