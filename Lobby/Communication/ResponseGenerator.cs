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

        public static PlayerInfoModel GetPlayerInfoModel(Player player)
        {
            var result = new PlayerInfoModel()
            {
                Name = player.Nickname,
            };

            return result;
        }

        public static SeatInfoModel GetSeatInfoModel(Seat seat)
        {
            var result = new SeatInfoModel()
            {
                Status = seat.Status,
                Number = seat.Number,
            };

            if (seat.Status == SeatState.IsOccupied)
            {
                result.Player = GetPlayerInfoModel(seat.PlayerOnTable.Player);
                result.Player.ChipAmount = seat.PlayerOnTable.ChipAmount;
            }

            return result;
        }

        public static TableInfoModel GetTableInfoModel(CashTable table)
        {
            var result = new TableInfoModel()
            {    
                Id = table.Id,
                Name = table.Name,
                Seats = table.Seats.ToList().Select(seat => GetSeatInfoModel(seat)).ToArray(),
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
                    BetAmount = player.BetAmount,
                    SeatNumber = player.Seat.Number,
                    AmountLeft = player.ChipAmount,
                };
                result.Bets.Add(betModel);
            }

            return result;
        }
    }
}
