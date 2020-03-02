using System.Collections.Generic;

namespace Lobby.Models.Tournamnet
{
    public class TournamentInfoModel
    {
        public string Name { get; set; }
        public List<TournamentPlayerInfoModel> Players { get; set; }
    }
}