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
        public int Reward { get; }
        public AchievementType Type { get; }

        private Combination _combination;

        public CombinationAchievement(int id, Combination combination, string title, int reward)
        {
            Id = id;
            _combination = combination;
            Level = 0;
            Type = AchievementType.CombinationAchievement;
            Title = title;
            Reward = reward;
        }
        
        public bool CheckAchievement(Combination combination)
        {
            return Level == 0 && _combination == combination;
        }

        public void UnlockNextLevel(PlayerOnTable playerOnTable)
        {
            if (Level == 0)
            {
                Level++;
                playerOnTable.Player.Points += Reward;
            }
        }
    }
}