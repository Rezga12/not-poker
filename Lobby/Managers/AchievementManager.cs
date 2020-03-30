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
                    achievement.UnlockNextLevel(playerOnTable);
                    
                    if (GameManager.CommunicationManager.PokerRoomConnections.TryGetValue(playerOnTable.Player.Id,
                        out var connectionId))
                    {
                        Task.Run(async () => await GameManager.HubContext.Clients.Client(connectionId).SendAsync(
                            "AchievementUnlocked",
                            ResponseGenerator.GetUnlockModel(achievement,playerOnTable.Player)));
                    }
                }
            }
        }

        public List<IAchievement> GetAvailableAchievements()
        {
            var result = new List<IAchievement>
            {
                new CombinationAchievement(1, Combination.TwoPair, "Get Two Pair In a Hand",20),
                new CombinationAchievement(2, Combination.ThreeOfAKind, "Get Three Of a Kind In a Hand", 35),
            };

            return result;
        }
    }
}