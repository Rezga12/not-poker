using GameLogic.Achievement.Enums;
using GameLogic.Achievement.Interfaces;
using GameLogic.Enums;

namespace GameLogic.Achievement
{
    public class CombinationAchievement : IAchievement
    {
        public int Id { get; }
        public string Title { get; }
        public int Level { get; private set; }
        public AchievementType Type { get; }

        private Combination _combination;

        public CombinationAchievement(int id, Combination combination, string title)
        {
            Id = id;
            _combination = combination;
            Level = 0;
            Type = AchievementType.CombinationAchievement;
            Title = title;
        }
        
        public bool CheckAchievement(Combination combination)
        {
            return _combination == combination;
        }

        public void UnlockNextLevel()
        {
            Level++;
        }
    }
}