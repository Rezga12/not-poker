namespace Lobby.Models
{
    public class SitResponseModel
    {
        public bool Result { get; set; }

        public int BuyInAmount { get; set; }

        public int SeatNumber { get; set; }

        public string TableId { get; set; }
    }
}