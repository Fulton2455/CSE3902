using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using _3902sprint0.Environment.Rooms;

namespace _3902sprint0.NPCs
{
    /// <summary>Owns both shopkeepers and their rupee-based shop interfaces.</summary>
    public sealed class NpcManager
    {
        private const int PanaceaPrice = 1;
        private const int BombPrice = 1;
        private const int CompassPrice = 3;
        private const int MapPrice = 2;
        private const int FireScrollPrice = 3;
        private const int OfferCount = 4;
        private const float InteractionDistance = 145f;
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
        private const int CellSize = 64;
        private const int MiddleFireColumn = 14;
        private const int MiddleFireRow = 6;
        private const string BossShopRoom = "d2_c2";
        private static readonly Vector2 ShopkeeperPosition = new Vector2(MiddleFireColumn * CellSize, MiddleFireRow * CellSize);
        private static readonly Vector2 BossShopkeeperPosition = new Vector2(900, 480);
        private static readonly Vector2 PromptOffset = new Vector2(-95, -55);
        private static readonly Color PanelColor = new Color(15, 15, 25, 245);
        private static readonly Keys[] BuyKeys = { Keys.D1, Keys.D2, Keys.D3, Keys.D4 };
        private static readonly Keys[] NumPadBuyKeys = { Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4 };

        private readonly Player player;
        private readonly Inventory inventory;
        private readonly RoomManager rooms;
        private readonly Texture2D pixel;
        private readonly Texture2D oldManTexture;
        private readonly SpriteFont font;
        private readonly Action<int> updateBombHud;
        private readonly ShopState originalShop;
        private readonly ShopState bossShop;
        private readonly bool[] previousBuy = new bool[OfferCount];
        private bool previousInteract;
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

            // Items are created only after a successful purchase, so each purchase gets
            // its own cooldown/state instead of sharing an item instance with the shop.
            var panacea = new ShopOffer("Panacea Bottle (restores health and mana)", PanaceaPrice,
                () => new PanaceaBottle(panaceaTexture));
            var bomb = new ShopOffer("Bomb", BombPrice,
                (Action)(() => player.BombCount++));
            var compass = new ShopOffer("Compass", CompassPrice,
                (Action)(() => inventory.HaveCompass = true));
            var map = new ShopOffer("Map (reveals the whole dungeon on the minimap)", MapPrice,
                (Action)(() => inventory.AddMap()));
            var fireScroll = new ShopOffer("Fire Scroll", FireScrollPrice,
                () => new FireScrollBlast(fireScrollTexture, fireballs));

            originalShop = new ShopState(ShopkeeperPosition, new[] { panacea, bomb, compass, map });

            ShopOffer[] pool = { panacea, fireScroll, bomb, compass, map };
            bossShop = new ShopState(BossShopkeeperPosition, PickRandom(pool, OfferCount));
        }

        private static ShopOffer[] PickRandom(ShopOffer[] pool, int count)
        {
            Random random = new Random();
            for (int i = pool.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            return pool[..count];
        }

        private ShopState CurrentShop
        {
            get
            {
                string roomId = rooms.Current.Data.Id;
                if (roomId == OldManRoom) return originalShop;
                if (roomId == BossShopRoom) return bossShop;
                return null;
            }
        }

        private bool IsNearby(ShopState shop) =>
            Vector2.Distance(player.getPosition(), shop.Shopkeeper.Position) <= InteractionDistance;

        public void Update(GameTime gameTime)
        {
            ShopState shop = CurrentShop;
            bool nearby = shop != null && IsNearby(shop);
            KeyboardState keys = Keyboard.GetState();
            bool interact = keys.IsKeyDown(Keys.E);

            if (nearby && interact && !previousInteract)
                shop.IsOpen = !shop.IsOpen;
            if (shop != null && !nearby)
                shop.IsOpen = false;

            // Leaving a shop's room closes it.
            if (shop != originalShop) originalShop.IsOpen = false;
            if (shop != bossShop) bossShop.IsOpen = false;

            for (int i = 0; i < OfferCount; i++)
            {
                bool buy = keys.IsKeyDown(BuyKeys[i]) || keys.IsKeyDown(NumPadBuyKeys[i]);
                if (shop != null && shop.IsOpen && buy && !previousBuy[i])
                    Purchase(shop.Offers[i]);
                previousBuy[i] = buy;
            }

            if (statusTimer > 0)
                statusTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            previousInteract = interact;
        }

        private void Purchase(ShopOffer offer)
        {
            if (player.RupeeCount < offer.Price)
            {
                ShowStatus("Not enough rupees! This costs " + offer.Price + ".");
                return;
            }

            if (offer.CreateItem != null)
            {
                inventory.AddItem(offer.CreateItem());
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
            ShopState shop = CurrentShop;
            if (shop == null) return;

            shop.Shopkeeper.Draw(spriteBatch, oldManTexture);

            if (shop.IsOpen)
                DrawPanel(spriteBatch, shop);
            else if (IsNearby(shop))
                spriteBatch.DrawString(font, "Press E to browse shop", shop.Shopkeeper.Position + PromptOffset, Color.White);
        }

        private void DrawPanel(SpriteBatch spriteBatch, ShopState shop)
        {
            Rectangle box = new Rectangle(BoxX, BoxY, BoxWidth, BoxHeight);
            spriteBatch.Draw(pixel, box, PanelColor);
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, BorderHeight), Color.Goldenrod);
            spriteBatch.DrawString(font, "OLD MAN'S SHOP", new Vector2(box.X + TitleOffsetX, box.Y + TitleOffsetY), Color.Gold);
            spriteBatch.DrawString(font, "Your rupees: " + player.RupeeCount,
                new Vector2(box.X + RupeeTextOffsetX, box.Y + TitleOffsetY), Color.LightGreen);

            for (int i = 0; i < shop.Offers.Length; i++)
            {
                ShopOffer offer = shop.Offers[i];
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
