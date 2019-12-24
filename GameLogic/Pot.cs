using System.Collections.Generic;

namespace GameLogic
{
    public class Pot
    {
        public int Amount { get; set; }
        public HashSet<PlayerOnTable> ContestantPlayers { get; set; }

        public Pot()
        {
            ContestantPlayers = new HashSet<PlayerOnTable>();
            Amount = 0;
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