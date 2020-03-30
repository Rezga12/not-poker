using System;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament.Engine
{
    public class SitAndGoTournament :  BaseTournament
    {
        public SitAndGoTournament(long id, PokerGame pokerGame, string configFile) : base(id, pokerGame, configFile)
        {
            TournamentStartType = TournamentStartType.SitAndGo;
        }

        public override bool RegisterPlayer(Player player)
        {
            var success = base.RegisterPlayer(player);

            if (success)
            {
                Console.WriteLine("num entries: " + NumEntries);
                if (NumEntries == TournamentConfig.MaxPlayers)
                {
                    State = TournamentState.Seating;
                    InitTimer.Start();
                    TournamentInfoUpdate();
                }
            }

            return success;
        }
    }
}