using System.Collections.Generic;

namespace GameLogic
{
    public class Pot
    {
        public int TotalAmount { get; set; }
        public bool IsClosed { get; set; }
        public int PlayerLimitAmount { get; set; }
        public HashSet<PlayerOnTable> ContestantPlayers { get; set; }
        
        public List<PlayerOnTable> Winners { get; set; }

        public Pot()
        {
            ContestantPlayers = new HashSet<PlayerOnTable>();
            Winners = new List<PlayerOnTable>();
        }

        public void AddContestantPlayer(PlayerOnTable player)
        {
            if (!ContestantPlayers.Contains(player))
            {
                ContestantPlayers.Add(player);
            }
        }
        
    }
}