namespace Lobby.Models.Achievements
{
    public class AchievementUnlockModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public int Reward { get; set; }
        public int Points { get; set; }
    }
}