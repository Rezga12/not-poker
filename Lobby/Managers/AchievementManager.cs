using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLogic;
using GameLogic.Achievement;
using GameLogic.Achievement.Enums;
using GameLogic.Achievement.Interfaces;
using GameLogic.Enums;
using Lobby.Communication;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Managers
{
    public class AchievementManager : IObserver
    {
        public AchievementManager()
        {
            
        }

        public void OnNotify(PlayerOnTable playerOnTable, EventType eventType)
        {
            switch (eventType)
            {
                case EventType.CombinationChanged:
                    CheckCombinationAchievement(playerOnTable);
                    break;
                case EventType.GamePlayed:
                    break;
            }
        }

        public void CheckCombinationAchievement(PlayerOnTable playerOnTable)
        {
            var achievements = playerOnTable.Player.Achievements
                .Where(a => a.Type == AchievementType.CombinationAchievement).ToList();

            foreach (var achievement in achievements)
            {
                if (achievement.CheckAchievement(playerOnTable.Combination))
                {
                    achievement.UnlockNextLevel();

                    if (GameManager.CommunicationManager.PokerRoomConnections.TryGetValue(playerOnTable.Player.Id,
                        out var connectionId))
                    {
                        Task.Run(async () => await GameManager.HubContext.Clients.Client(connectionId).SendAsync(
                            "AchievementUnlocked",
                            ResponseGenerator.GetAchievementInfoModel(achievement)));
                    }
                }
            }
        }

        public List<IAchievement> GetAvailableAchievements()
        {
            var result = new List<IAchievement>
            {
                new CombinationAchievement(1, Combination.TwoPair, "Get Two Pair"),
                new CombinationAchievement(2, Combination.ThreeOfAKind, "GEt three of a kind"),
            };

            return result;
        }
    }
}