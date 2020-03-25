using System.Collections.Generic;
using Lobby.Repositories.Models;

namespace Lobby.Models.Shop
{
    public class ShopInfoModel
    {
        public List<ShopItem> ShopItems { get; set; }
        public int Points { get; set; }
    }
}