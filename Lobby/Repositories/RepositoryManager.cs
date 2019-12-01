namespace Lobby.Repositories
{
    public static class RepositoryManager
    {
        public static PlayerRepository PlayerRepository;

        static RepositoryManager()
        {
            PlayerRepository = new PlayerRepository();
        }
    }
}