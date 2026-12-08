using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0.NPCs
{
    internal sealed class ShopOffer
    {
        public string Name { get; }
        public int Price { get; }
        public Func<IItem> CreateItem { get; }
        public Action PurchaseAction { get; }

        public ShopOffer(string name, int price, Func<IItem> createItem)
        {
            Name = name;
            Price = price;
            CreateItem = createItem;
        }


        public ShopOffer(string name, int price, Action purchaseAction)
        {
            Name = name;
            Price = price;
            PurchaseAction = purchaseAction;
        }
    }

    internal sealed class ShopState
    {
        public OldMan Shopkeeper { get; }
        public ShopOffer[] Offers { get; }
        public bool IsOpen;

        public ShopState(Vector2 position, ShopOffer[] offers)
        {
            Shopkeeper = new OldMan(position);
            Offers = offers;
        }
    }
}
