namespace Lobby.Models.Tournamnet.Unregister
{
    public class UnregisterRequestModel
    {
        public string Username { get; set; }
        public long TournamentId { get; set; }
    }
}