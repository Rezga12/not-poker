namespace Lobby.Models
{
    public class TableStateInfoModel
    { 
        public int Id { get; set; }
        
        public SeatInfoModel[] Seats { get; set; }
    }
}