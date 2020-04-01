using System.Collections.Generic;
using Lobby.Models.Table;

namespace Lobby.Models.Lobby
{
    public class LobbyModel
    {
        public List<TableInfoModel> TableInfoList { get; set; }
        public int Balance { get; set; }
    }
}