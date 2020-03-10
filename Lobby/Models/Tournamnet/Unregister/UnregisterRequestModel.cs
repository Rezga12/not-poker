namespace Lobby.Models.Tournament.Unregister
{
    public class UnregisterRequestModel
    {
        public string Username { get; set; }
        public long TournamentId { get; set; }
    }
}