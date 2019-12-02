using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using Lobby.Models;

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

            if (seat.Status == SeatStatus.IsOccupied)
            {
                result.Player = GetPlayerInfoModel(seat.Player.Player);
                result.Player.ChipAmount = seat.Player.ChipAmount;
            }

            return result;
        }

        public static TableInfoModel GetTableInfoModel(Table table)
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

    }
}
