using GameLogic;
using Lobby.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Lobby.Managers
{
    public static class GameManager
    {
        public static TableManager TableManager { get; }

        public static PlayerManager PlayerManager { get; }
        
        public static CommunicationManager CommunicationManager { get; }

        public static IHubContext<PokerHub> HubContext { get; set; }
        
        public static TournamentManager TournamentManager { get; set; }

        public static AchievementManager AchievementManager { get; set; }

        static GameManager()
        {
            AchievementManager = new AchievementManager();
            TableManager = new TableManager();
            PlayerManager = new PlayerManager();
            CommunicationManager = new CommunicationManager();
            TournamentManager = new TournamentManager();
        }
    }
}
