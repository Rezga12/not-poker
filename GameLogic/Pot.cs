using System.Collections.Generic;

namespace GameLogic
{
    public class Pot
    {
        public int Amount { get; set; }
        public HashSet<PlayerOnTable> ContestantPlayers { get; set; }
        
        public List<PlayerOnTable> Winners { get; set; }

        public Pot()
        {
            ContestantPlayers = new HashSet<PlayerOnTable>();
            Amount = 0;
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