using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Enums;
using GameLogic.Tournament;
using Lobby.Managers;
using Lobby.Models;
using Lobby.Models.Betting;
using Lobby.Models.Game;
using Lobby.Models.Game.ActionTypes;
using Lobby.Models.Tournamnet;

namespace Lobby.Communication
{
    public static class ResponseGenerator
    {
        public static PlayerInfoModel GetPlayerInfoModel(PlayerOnTable playerOnTable, int playerId = -1)
        {
            bool closed = playerId != playerOnTable.Player.Id &&
                          playerOnTable.CardsClosed;

            var result = new PlayerInfoModel()
            {    
                Id = playerOnTable.Player.Id,
                Name = playerOnTable.Player.Nickname,
                BetAmount = playerOnTable.CurrentRoundBetAmount,
                ChipAmount = playerOnTable.ChipAmount,
                HoleCards = GetCardsModelList(playerOnTable.HoleCards, closed),
                GameState = playerOnTable.GameState,
                PlayerState = playerOnTable.State,
                Combination = closed ? Combination.None : playerOnTable.Combination,
            };

            return result;
        }

        private static List<CardModel> GetCardsModelList(List<Card> holeCards, bool closed)
        {      
            var result = new List<CardModel>();

            foreach (var card in holeCards)
            {
                var cardModel = new CardModel()
                {
                    Rank = closed ? Rank.None : card.Rank,
                    Suit = closed ? Suit.None : card.Suit,
                };

                result.Add(cardModel);
            }

            return result;
        }

        public static TournamentPlayerInfoModel GetTournamentPlayerModel(Player player)
        {
            return new TournamentPlayerInfoModel()
            {
                Name = player.Nickname,
            };
        }

        public static TournamentInfoModel GetTournamentInfo(BaseTournament tournament, int userId)
        {
            return new TournamentInfoModel()
            {
                Id = tournament.Id,
                Name = tournament.Name, 
                Players = tournament.RegisteredPlayers.Values.Select(GetTournamentPlayerModel).ToList(),
                UserRegistered = tournament.RegisteredPlayers.ContainsKey(userId),
            };
        }

        public static SeatInfoModel GetSeatInfoModel(Seat seat, int playerId = -1)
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
                result.Player = GetPlayerInfoModel(seat.PlayerOnTable, playerId);
            }

            return result;
        }

        public static TableInfoModel GetTableInfoModel(CashTable table, int playerId = -1)
        {
            var activePlayerSeat = 0;
                
            if (table.CurrentHand != null)
            {
                activePlayerSeat = table.CurrentHand.PlayerToAct?.Seat.Number ?? 0;
            }

            var isSitOut = false;
            var currentCombination = Combination.None;
            var isReserving = false;
            
            foreach (var seat in table.Seats)
            {
                if (seat.Status == SeatState.IsOccupied)
                {
                    if (seat.PlayerOnTable?.Player.Id == playerId)
                    {
                        isSitOut = true;
                        currentCombination = seat.PlayerOnTable?.Combination ?? Combination.None;
                        isReserving = seat.Status == SeatState.IsReserved;
                        break;
                    }
                }
            }

            var winnerList = new List<string>();
            if (table.CurrentHand != null)
            {
                foreach (var pot in table.CurrentHand.Pots)
                {
                    if (pot.Winners.Count > 0)
                    {
                        foreach (var player in pot.Winners)
                        {
                            winnerList.Add(player.Player.Nickname);
                        }
                    }
                }
            }
            
            
            var result = new TableInfoModel()
            {    
                Id = table.Id,
                Name = table.Name,
                Seats = table.Seats.ToList().Select((seat) => GetSeatInfoModel(seat,playerId)).ToArray(),
                IsEmpty = table.IsEmpty,
                IsFull = table.IsFull,
                MaxBuyIn = table.MaxBuyIn,
                MinBuyIn = table.MinBuyIn,
                Pots = new List<int>(),
                Rake = table.CurrentHand?.Rake ?? 0,
                BettingRound = table.CurrentHand?.PokerGame.CurrentBettingRound ?? 0,
                WindowCards = GetCardsModelList(table.CurrentHand?.PokerGame.WindowCards ?? new List<Card>(), false),
                PlayerToActSeatNumber = activePlayerSeat,
                BigBlindAMount = table.PokerGame.Stakes.BigBlind,
                SmallBlindAmount = table.PokerGame.Stakes.SmallBlind,
                IsEarlyShowdown = table.CurrentHand?.IsEarlyShowdown ?? false,
                IsUserTurn = table.CurrentHand?.PlayerToAct != null && 
                             table.CurrentHand?.PlayerToAct.Player.Id == playerId,
                TimeToAct = table.CurrentHand?.TimeToAct() ?? 0,
                MaxTimeToAct = table.TimeToAct,
                IsPlayerSittingOut = isSitOut,
                Winners = winnerList,
                Combination = currentCombination,
                IsReserving = isReserving,
            };

            if (table.CurrentHand != null)
            {
                foreach (var pot in table.CurrentHand.Pots)
                {
                    result.Pots.Add(pot.Amount);
                }
            }

            return result;
        }

        public static PlayerActionNotificationModel GetPlayerActionNotificationModel(PlayerOnTable playerOnTable)
        {
            var result = new PlayerActionNotificationModel()
            {
                ChipAmount = playerOnTable.ChipAmount,
                TimeToAct = playerOnTable.GetTimeToAct(),
            };

            foreach (var action in playerOnTable.GetActions())
            {
                switch (action)
                {
                    case ActionType.Fold:
                        result.FoldActionModel = new FoldActionModel();
                        break;
                    case ActionType.Check:
                        result.CheckActionModel = new CheckActionModel();
                        break;
                    case ActionType.Call:
                        result.CallActionModel = new CallActionModel()
                        {
                            AmountToCall = playerOnTable.AmountToCall()
                        };
                        break;
                    case ActionType.Bet:
                        result.BetActionModel = new BetActionModel()
                        {
                            MinAmount = playerOnTable.MinBetAmount(),
                            MaxAmount = playerOnTable.ChipAmount,
                        };
                        break;
                    case ActionType.Raise:
                        if (playerOnTable.AmountToCall() < playerOnTable.ChipAmount)
                        {
                            result.RaiseActionModel = new RaiseActionModel()
                            {
                                MinAmount = playerOnTable.MinRaiseAmount(),
                                MaxAmount = playerOnTable.ChipAmount,
                            };
                        }
                        
                        break;
                    case ActionType.Muck:
                        result.MuckQuestion = true;
                        break;
                }
            }

            return result;
        }
    }
}
