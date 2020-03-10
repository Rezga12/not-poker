using System.Collections.Generic;
using Lobby.Models.Tournament;

namespace Lobby.Models.Tournamnet
{
    public class TournamentInfoModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public List<TournamentPlayerInfoModel> Players { get; set; }
        public List<TableInfoModel> Tables { get; set; }
        public bool UserRegistered { get; set; }
    }
}