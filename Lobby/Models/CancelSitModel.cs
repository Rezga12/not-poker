namespace Lobby.Models
{
    public class CancelSitModel
    {
        public string SessionId { get; set; }
        public int SeatId { get; set; }
        public int TableId { get; set; }
    }
}