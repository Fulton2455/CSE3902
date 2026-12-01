using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using _3902sprint0.Environment.Rooms;

namespace _3902sprint0.NPCs
{
    /// <summary>Owns both shopkeepers and their rupee-based shop interfaces.</summary>
    public sealed class NPCmanager
    {
        private sealed class ShopOffer
        {
            public string Name { get; }
            public int Price { get; }
            public Func<Iitem> CreateItem { get; }
            public Action PurchaseAction { get; }

            public ShopOffer(string name, int price, Func<Iitem> createItem)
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

        private sealed class ShopState
        {
            public string RoomId { get; }
            public OldMan Shopkeeper { get; }
            public ShopOffer[] Offers { get; }
            public bool IsOpen;

            public ShopState(string roomId, Vector2 position, ShopOffer[] offers)
            {
                RoomId = roomId;
                Shopkeeper = new OldMan(position);
                Offers = offers;
            }
        }

        private const float InteractionDistance = 145f;
        private readonly Player player;
        private readonly Inventory inventory;
        private readonly RoomManager rooms;
        private readonly Texture2D pixel;
        private readonly Texture2D oldManTexture;
        private readonly SpriteFont font;
        private readonly Action<int> updateBombHud;
        private readonly ShopState originalShop;
        private readonly ShopState bossShop;
        private bool previousInteract;
        private bool previousBuy1;
        private bool previousBuy2;
        private bool previousBuy3;
        private bool previousBuy4;
        private string statusMessage = "";
        private float statusTimer;

        public NPCmanager(Player player, Inventory inventory, RoomManager rooms,
            Texture2D pixel, SpriteFont font, Texture2D panaceaTexture,
            Texture2D fireScrollTexture, fireballManager fireballs, Texture2D oldManTexture,
            Action<int> updateBombHud = null)
        {
            this.player = player;
            this.inventory = inventory;
            this.rooms = rooms;
            this.pixel = pixel;
            this.font = font;
            this.updateBombHud = updateBombHud;
            this.oldManTexture = oldManTexture;

            // Keep the original first-floor shop and its original, fixed inventory.
            ShopOffer[] originalOffers =
            {
                new ShopOffer("Panacea Bottle (restores health and mana)", 1,
                    () => new PanaceaBottle(panaceaTexture)),
                new ShopOffer("Bomb", 1,
                    (Action)(() => player.BombCount++)),
                new ShopOffer("Compass", 3,
                    (Action)(() => inventory.haveCompass = true)),
                new ShopOffer("Map (reveals the whole dungeon on the minimap)", 2,
                    (Action)(() => inventory.addMap()))
            };
            originalShop = new ShopState("d1_c6", new Vector2(900, 480), originalOffers);

            // The second shop is just before the boss. Its four offers are randomly
            // selected, without duplicates, from this five-item pool at game start.
            var randomPool = new List<ShopOffer>
            {
                new ShopOffer("Panacea Bottle (restores health and mana)", 1,
                    () => new PanaceaBottle(panaceaTexture)),
                new ShopOffer("Fire Scroll", 3,
                    () => new FireScroll(fireScrollTexture, fireballs)),
                new ShopOffer("Bomb", 1,
                    (Action)(() => player.BombCount++)),
                new ShopOffer("Compass", 3,
                    (Action)(() => inventory.haveCompass = true)),
                new ShopOffer("Map (reveals the whole dungeon on the minimap)", 2,
                    (Action)(() => inventory.addMap()))
            };
            Random random = new Random();
            for (int i = randomPool.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                ShopOffer temp = randomPool[i];
                randomPool[i] = randomPool[j];
                randomPool[j] = temp;
            }
            ShopOffer[] randomOffers = randomPool.GetRange(0, 4).ToArray();
            bossShop = new ShopState("d2_c2", new Vector2(900, 480), randomOffers);
        }

        private ShopState CurrentShop
        {
            get
            {
                string roomId = rooms.Current.Data.Id;
                if (roomId == originalShop.RoomId) return originalShop;
                if (roomId == bossShop.RoomId) return bossShop;
                return null;
            }
        }

        public void Update(GameTime gameTime)
        {
            ShopState shop = CurrentShop;
            bool nearby = shop != null &&
                Vector2.Distance(player.getPosition(), shop.Shopkeeper.Position) <= InteractionDistance;
            KeyboardState keys = Keyboard.GetState();
            bool interact = keys.IsKeyDown(Keys.E);
            bool buy1 = keys.IsKeyDown(Keys.D1) || keys.IsKeyDown(Keys.NumPad1);
            bool buy2 = keys.IsKeyDown(Keys.D2) || keys.IsKeyDown(Keys.NumPad2);
            bool buy3 = keys.IsKeyDown(Keys.D3) || keys.IsKeyDown(Keys.NumPad3);
            bool buy4 = keys.IsKeyDown(Keys.D4) || keys.IsKeyDown(Keys.NumPad4);

            if (shop != null && nearby && interact && !previousInteract)
                shop.IsOpen = !shop.IsOpen;
            if (!nearby && shop != null)
                shop.IsOpen = false;
            originalShop.IsOpen = originalShop.IsOpen && shop == originalShop;
            bossShop.IsOpen = bossShop.IsOpen && shop == bossShop;

            if (shop != null && shop.IsOpen)
            {
                if (buy1 && !previousBuy1) Purchase(shop, 0);
                if (buy2 && !previousBuy2) Purchase(shop, 1);
                if (buy3 && !previousBuy3) Purchase(shop, 2);
                if (buy4 && !previousBuy4) Purchase(shop, 3);
            }

            if (statusTimer > 0)
                statusTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            previousInteract = interact;
            previousBuy1 = buy1;
            previousBuy2 = buy2;
            previousBuy3 = buy3;
            previousBuy4 = buy4;
        }

        private void Purchase(ShopState shop, int offerIndex)
        {
            if (offerIndex < 0 || offerIndex >= shop.Offers.Length) return;
            ShopOffer offer = shop.Offers[offerIndex];
            if (player.RupeeCount < offer.Price)
            {
                ShowStatus("Not enough rupees! This costs " + offer.Price + ".");
                return;
            }

            if (offer.CreateItem != null)
                inventory.AddItem(offer.CreateItem());
            else
            {
                offer.PurchaseAction();
                updateBombHud?.Invoke(player.BombCount);
            }

            player.RupeeCount -= offer.Price;
            ShowStatus("Purchased " + offer.Name + "!");
        }

        private void ShowStatus(string message)
        {
            statusMessage = message;
            statusTimer = 2.5f;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            ShopState shop = CurrentShop;
            if (shop == null) return;

            shop.Shopkeeper.Draw(spriteBatch, oldManTexture);
            bool nearby = Vector2.Distance(player.getPosition(), shop.Shopkeeper.Position) <= InteractionDistance;
            if (nearby && !shop.IsOpen)
                spriteBatch.DrawString(font, "Press E to browse shop",
                    shop.Shopkeeper.Position + new Vector2(-95, -55), Color.White);

            if (!shop.IsOpen) return;

            Rectangle box = new Rectangle(300, 785, 1220, 340);
            spriteBatch.Draw(pixel, box, new Color(15, 15, 25, 245));
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, 4), Color.Goldenrod);
            spriteBatch.DrawString(font, "OLD MAN'S SHOP", new Vector2(box.X + 28, box.Y + 18), Color.Gold);
            spriteBatch.DrawString(font, "Your rupees: " + player.RupeeCount,
                new Vector2(box.X + 850, box.Y + 18), Color.LightGreen);

            for (int i = 0; i < shop.Offers.Length; i++)
            {
                ShopOffer offer = shop.Offers[i];
                string line = (i + 1) + ". " + offer.Name + "  -  " + offer.Price + " rupee(s)";
                spriteBatch.DrawString(font, line,
                    new Vector2(box.X + 35, box.Y + 75 + i * 55), Color.White);
            }

            spriteBatch.DrawString(font, "Press 1 / 2 / 3 / 4 to purchase. Press E to leave.",
                new Vector2(box.X + 35, box.Bottom - 55), Color.LightGray);
            if (statusTimer > 0)
                spriteBatch.DrawString(font, statusMessage,
                    new Vector2(box.X + 620, box.Y + 125), Color.Yellow);
        }
    }
}
