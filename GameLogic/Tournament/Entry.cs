using System.Collections.Generic;

namespace GameLogic.Tournament
{
    public class Entry
    {
        public int MinValue { get; set; }
        public int MaxValue { get; set; }
        public int PlacesPaid { get; set; }
        public int SatelliteTickets { get; set; }
        public List<Award> AwardRecords { get; set; }
    }
}