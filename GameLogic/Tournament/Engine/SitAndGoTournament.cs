using System;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament.Engine
{
    public class SitAndGoTournament :  BaseTournament
    {
        public SitAndGoTournament(long id, PokerGame pokerGame) : base(id, pokerGame)
        {
            
        }

        public override bool RegisterPlayer(Player player)
        {
            var success = base.RegisterPlayer(player);

            if (success)
            {
                Console.WriteLine(NumEntries);
                if (NumEntries == TournamentConfig.MaxPlayers)
                {
                    State = TournamentState.Seating;
                    InitTimer.Start();
                }
            }

            return success;
        }
    }
}