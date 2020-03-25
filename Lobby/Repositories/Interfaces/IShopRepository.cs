using System.Collections.Generic;
using GameLogic;
using Lobby.Repositories.Models;

namespace Lobby.Repositories.Interfaces
{
    public interface IShopRepository
    {
        List<ShopItem> GetShopItems();
        bool PurchaseShopItem(Player player, int itemId);
        bool ContainsItem(int id);
        ShopItem GetItem(int id);
    }
}