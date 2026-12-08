using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using _3902sprint0.Environment.Rooms;

namespace _3902sprint0.NPCs
{
    /// <summary>Owns the friendly shopkeeper and the rupee-based shop interface.</summary>
    public sealed class NpcManager
    {
        private sealed class ShopOffer
        {
            public string Name { get; }
            public int Price { get; }
            public Func<IItem> CreateItem { get; }
            public Action PurchaseAction { get; }



            // Use this constructor when the purchase creates an inventory item.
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

        private const int PanaceaPrice = 1;
        private const int BombPrice = 1;
        private const int CompassPrice = 3;
        private const int MapPrice = 2;
        private const int PanaceaIndex = 0;
        private const int BombIndex = 1;
        private const int CompassIndex = 2;
        private const int MapIndex = 3;
        private const float StatusDuration = 2.5f;
        private const int BoxX = 300;
        private const int BoxY = 785;
        private const int BoxWidth = 1220;
        private const int BoxHeight = 340;
        private const int BorderHeight = 4;
        private const int TitleOffsetX = 28;
        private const int TitleOffsetY = 18;
        private const int RupeeTextOffsetX = 850;
        private const int TextOffsetX = 35;
        private const int FirstOfferOffsetY = 75;
        private const int OfferSpacing = 55;
        private const int FooterHeight = 55;
        private const int StatusOffsetX = 620;
        private const int StatusOffsetY = 125;
        private static readonly Vector2 PromptOffset = new Vector2(-95, -55);
        private static readonly Color PanelColor = new Color(15, 15, 25, 245);

        private readonly Player player;
        private readonly Inventory inventory;
        private readonly RoomManager rooms;
        private readonly Texture2D pixel;
        private readonly Texture2D oldManTexture;
        private readonly SpriteFont font;
        private readonly Action<int> updateBombHud;
        private const int CellSize = 64;
        private const int MiddleFireColumn = 14;
        private const int MiddleFireRow = 6;
        private static readonly Vector2 ShopkeeperPosition = new Vector2(MiddleFireColumn * CellSize, MiddleFireRow * CellSize);

        private readonly OldMan oldMan = new OldMan(ShopkeeperPosition);
        private readonly ShopOffer[] offers;
        private bool previousInteract;
        private bool previousBuy1;
        private bool previousBuy2;
        private bool previousBuy3;
        private bool previousBuy4;
        private string statusMessage = "";
        private float statusTimer;

        public string OldManRoom = "d1_a3";

        public NpcManager(Player player, Inventory inventory, RoomManager rooms,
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
                new ShopOffer("Panacea Bottle (restores health and mana)", PanaceaPrice,
                    () => new PanaceaBottle(panaceaTexture)),
                new ShopOffer("Bomb", BombPrice,
                    (Action)(() => player.BombCount++)),
                new ShopOffer("Compass", CompassPrice,
                    (Action)(() => inventory.HaveCompass = true)),
                new ShopOffer("Map (reveals the whole dungeon on the minimap)", MapPrice,
                    (Action)(() => inventory.AddMap()))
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
            bool inShopRoom = rooms.Current.Data.Id == OldManRoom;
            bool nearby = inShopRoom && Vector2.Distance(player.getPosition(), oldMan.Position) <= InteractionDistance;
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
                if (buy1 && !previousBuy1) Purchase(PanaceaIndex);
                if (buy2 && !previousBuy2) Purchase(BombIndex);
                if (buy3 && !previousBuy3) Purchase(CompassIndex);
                if (buy4 && !previousBuy4) Purchase(MapIndex);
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
            ShopOffer offer = offers[offerIndex];

            if (player.RupeeCount < offer.Price)
            {
                ShowStatus("Not enough rupees! This costs " + offer.Price + ".");
                return;
            }

            if (offer.CreateItem != null)
            {
                IItem item = offer.CreateItem();
                inventory.AddItem(item);
            }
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
            statusTimer = StatusDuration;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (rooms.Current.Data.Id != OldManRoom) return;

            oldMan.Draw(spriteBatch, oldManTexture);

            shop.Shopkeeper.Draw(spriteBatch, oldManTexture);
            bool nearby = Vector2.Distance(player.getPosition(), shop.Shopkeeper.Position) <= InteractionDistance;
            if (nearby && !shop.IsOpen)
                spriteBatch.DrawString(font, "Press E to browse shop",
                    shop.Shopkeeper.Position + new Vector2(-95, -55), Color.White);

            bool nearby = Vector2.Distance(player.getPosition(), oldMan.Position) <= InteractionDistance;
            if (nearby && !shopOpen)
                spriteBatch.DrawString(font, "Press E to browse shop", oldMan.Position + PromptOffset, Color.White);

            if (shopOpen)
            {
                Rectangle box = new Rectangle(BoxX, BoxY, BoxWidth, BoxHeight);
                spriteBatch.Draw(pixel, box, PanelColor);
                spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, BorderHeight), Color.Goldenrod);
                spriteBatch.DrawString(font, "OLD MAN'S SHOP", new Vector2(box.X + TitleOffsetX, box.Y + TitleOffsetY), Color.Gold);
                spriteBatch.DrawString(font, "Your rupees: " + player.RupeeCount,
                    new Vector2(box.X + RupeeTextOffsetX, box.Y + TitleOffsetY), Color.LightGreen);

                for (int i = 0; i < offers.Length; i++)
                {
                    ShopOffer offer = offers[i];
                    string line = (i + 1) + ". " + offer.Name + "  -  " + offer.Price + " rupee(s)";
                    spriteBatch.DrawString(font, line,
                        new Vector2(box.X + TextOffsetX, box.Y + FirstOfferOffsetY + i * OfferSpacing), Color.White);
                }

                spriteBatch.DrawString(font, "Press 1 / 2 / 3 / 4 to purchase. Press E to leave.",
                    new Vector2(box.X + TextOffsetX, box.Bottom - FooterHeight), Color.LightGray);
                if (statusTimer > 0)
                    spriteBatch.DrawString(font, statusMessage,
                        new Vector2(box.X + StatusOffsetX, box.Y + StatusOffsetY), Color.Yellow);
            }
        }
    }
}
