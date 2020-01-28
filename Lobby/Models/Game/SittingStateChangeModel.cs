namespace Lobby.Models.Game
{
    public class SittingStateChangeModel
    {
        public int TableId { get; set; }
        public string SessionId { get; set; }
        public bool SittingOut { get; set; }
        
        public bool NextBigBlind { get; set; }
    }
}