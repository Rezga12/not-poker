namespace Lobby.Models.Tournamnet
{
    public class RebuyRequestModel
    {
        public string SessionId { get; set; }
        public int TableId { get; set; }
        public bool ReBuy { get; set; }
    }
}