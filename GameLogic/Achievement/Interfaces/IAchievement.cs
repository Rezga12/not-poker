using GameLogic.Achievement.Enums;
using GameLogic.Enums;

namespace GameLogic.Achievement.Interfaces
{
    public interface IAchievement
    {
        int Id { get; }
        string Title { get; }
        int Level { get; }
        int Reward { get; }
        AchievementType Type { get; }
        
        bool CheckAchievement(Combination combination);
        void UnlockNextLevel(PlayerOnTable playerOnTable);
    }
}