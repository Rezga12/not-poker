using System.Collections.Generic;
using System.Linq;
using GameLogic;
using Lobby.Repositories.Interfaces;
using Lobby.Repositories.Models;

namespace Lobby.Repositories.Implementations
{
    public class ShopRepositoryMock : IShopRepository
    {
        private readonly List<ShopItem> _shopItems;

        public ShopRepositoryMock()
        {
            var item1 = new ShopItem()
            {
                Id = 1,
                Description = "A cool hat for adults and kids. Comes in various sizes.",
                Name = "Cool Hat",
                Price = 25,
                ImageUrl = "https://www.dhresource.com/0x0/f2/albu/g7/M00/3E/09/rBVaSVpdRhGATq3YAAFs-ND7Dr0469.jpg"
            };
            var item2 = new ShopItem()
            {
                Id = 2,
                Description = "The Big Mac Menu From McDonald's.",
                Name = "Big Mac Menu",
                Price = 50,
                ImageUrl = "https://intu.co.uk/inside-source/app/uploads/2019/01/mcdonalds-calorie-hacks-1078x628.jpg",
            };
            var item3 = new ShopItem()
            {
                Id = 3,
                Description = "The Legendary Nokia 3310 Unlocked GSM Retro Stylish Cell Phone.",
                Name = "Nokia 3310",
                Price = 100,
                ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/91%2Bl%2B4-P7jL._AC_SX679_.jpg",
            };
            
            _shopItems = new List<ShopItem>()
            {
                item1,
                item2,
                item3,
            };
        }
        
        public List<ShopItem> GetShopItems()
        {
            return _shopItems.ToList();
        }

        public bool PurchaseShopItem(Player player, int itemId)
        {
            if (!ContainsItem(itemId))
            {
                return false;
            }

            var item = GetItem(itemId);

            if (item.Price > player.Points)
            {
                return false;
            }

            player.Points -= item.Price;
            // TODO transaction logic on purchasing an item

            return true;
        }

        public bool ContainsItem(int id)
        {
            return _shopItems.Count(item => item.Id == id) == 1;
        }

        public ShopItem GetItem(int id)
        {
            return _shopItems.First(item => item.Id == id);
        }
    }
}