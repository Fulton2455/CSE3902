// Erik Zhang
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Draws the inventory screen in the colors of the game's menus: the selected
    // item, the grid of collected items with a blinking cursor, the player's
    // supplies and the dungeon map. Every position comes from the open-screen
    // layout and is shifted by the slide offset while the screen slides in.
    public class InventoryScreenRenderer
    {
        private const string Title = "INVENTORY";
        private const float TitleScale = 2f;
        private const int TitleY = 64;
        private const int FrameInset = 16;
        private const int FrameThickness = 4;
        private const int BorderThickness = 2;
        private const int ShadowOffset = 2;
        private const int HeadingOffsetY = 24;
        private const int TextPadding = 20;
        private const int LineGap = 24;
        private const int LineHeight = 42;
        private const int FooterY = 1192;
        private const int FooterMargin = 64;

        // Selected item section.
        private const int SelectedBoxSize = 220;
        private const int SelectedIconPadding = 24;

        // Item grid.
        private const int GridIconPadding = 32;
        private const int SlotNumberInset = 10;
        private const int CursorMargin = 6;
        private const int CursorThickness = 4;
        private const int CursorBlinksPerSecond = 4;

        // Supplies list.
        private const int SupplyInset = 40;
        private const int SupplyIconSize = 48;
        private const int SupplyRowPitch = 72;
        private const int SupplyTextGap = 24;
        private const int MapIconInkInset = 8;
        private const int MapIconLineSpacing = 11;
        private const int MapIconLineThickness = 4;
        private const int MapIconLineCount = 3;
        private const float MissingOpacity = 0.35f;

        // Same palette as MenuRenderer.
        private static readonly Color BackgroundColor = new Color(16, 24, 16);
        private static readonly Color PanelColor = new Color(25, 34, 25);
        private static readonly Color CellColor = new Color(34, 46, 33);
        private static readonly Color SelectedCellColor = new Color(67, 83, 50);
        private static readonly Color BorderColor = new Color(140, 117, 71);
        private static readonly Color CursorColor = new Color(228, 196, 123);
        private static readonly Color TitleColor = new Color(223, 193, 123);
        private static readonly Color TextColor = new Color(229, 216, 181);
        private static readonly Color FadedTextColor = new Color(229, 216, 181) * 0.45f;
        private static readonly Color ShadowColor = Color.Black * 0.65f;

        private static readonly Color ParchmentColor = new Color(222, 200, 150);
        private static readonly Color InkColor = new Color(110, 80, 50);
        private static readonly Color DiamondKeyTint = Color.MediumPurple;   // same tint as the diamond key pickup

        private readonly Inventory inventory;
        private readonly Player player;
        private readonly ControlBindings controls;
        private readonly Texture2D pixel;
        private readonly SpriteFont font;
        private readonly Texture2D compassTexture;
        private readonly Texture2D rupeeTexture;
        private readonly Texture2D bombTexture;
        private readonly Texture2D keyTexture;

        // Set at the start of each Draw call.
        private int slideOffset;

        public InventoryScreenRenderer(Inventory inventory, Player player, ControlBindings controls,
            GameAssets assets, Texture2D keyTexture)
        {
            this.inventory = inventory;
            this.player = player;
            this.controls = controls;
            this.keyTexture = keyTexture;

            pixel = assets.WhitePixel;
            font = assets.MenuFont;
            compassTexture = assets.CompassTexture;
            rupeeTexture = assets.RupeeTexture;
            bombTexture = assets.BombTexture;
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime, int slideOffset, MapHUD map, int level)
        {
            this.slideOffset = slideOffset;

            DrawBackground(spriteBatch);
            DrawSelectedItem(spriteBatch);
            DrawItemGrid(spriteBatch, gameTime);
            DrawSupplies(spriteBatch);
            DrawMap(spriteBatch, gameTime, map, level);
            DrawControlsHint(spriteBatch);
        }

        private void DrawBackground(SpriteBatch spriteBatch)
        {
            Rectangle screen = new Rectangle(0, 0, ScreenScaler.VirtualWidth, ScreenScaler.VirtualHeight);
            FillRect(spriteBatch, screen, BackgroundColor);

            Rectangle frame = screen;
            frame.Inflate(-FrameInset, -FrameInset);
            DrawBorder(spriteBatch, frame, BorderColor, FrameThickness);

            DrawCenteredText(spriteBatch, Title, screen.Center.X, TitleY, TitleColor, TitleScale);
        }

        private void DrawSelectedItem(SpriteBatch spriteBatch)
        {
            Rectangle section = InventoryScreenLayout.SelectedItemSection;
            DrawSection(spriteBatch, section, "SELECTED ITEM");

            Rectangle box = new Rectangle(
                section.Center.X - SelectedBoxSize / 2,
                section.Y + InventoryScreenLayout.ContentOffsetY,
                SelectedBoxSize,
                SelectedBoxSize);

            DrawPanel(spriteBatch, box, CellColor);

            int centerX = section.Center.X;
            int textY = box.Bottom + LineGap;
            int maxWidth = section.Width - TextPadding * 2;
            IItem item = inventory.SelectedItem;

            if (item == null)
            {
                DrawCenteredText(spriteBatch, "NO ITEMS YET", centerX, textY, FadedTextColor, 1f, maxWidth);
                DrawCenteredText(spriteBatch, "OPEN CHESTS TO FIND SOME", centerX, textY + LineHeight, FadedTextColor, 1f, maxWidth);
                return;
            }

            ItemIcon.Draw(spriteBatch, item, Shift(box), SelectedIconPadding);

            string useHint = "PRESS " + KeyName(controls.UseItemKey) + " TO USE";
            DrawCenteredText(spriteBatch, item.Name.ToUpperInvariant(), centerX, textY, TextColor, 1f, maxWidth);
            DrawCenteredText(spriteBatch, useHint, centerX, textY + LineHeight, TitleColor, 1f, maxWidth);

            if (!item.IsOffCooldown)
            {
                DrawCenteredText(spriteBatch, "RECHARGING", centerX, textY + LineHeight * 2, FadedTextColor, 1f, maxWidth);
            }
        }

        private void DrawItemGrid(SpriteBatch spriteBatch, GameTime gameTime)
        {
            DrawSection(spriteBatch, InventoryScreenLayout.ItemGridSection, "ITEMS");

            for (int slot = 0; slot < Inventory.MaxItems; slot++)
            {
                Rectangle cell = InventoryScreenLayout.SlotBounds(slot);
                bool selected = slot == inventory.SelectedIndex;

                DrawPanel(spriteBatch, cell, selected ? SelectedCellColor : CellColor);

                if (slot < inventory.Items.Count)
                {
                    ItemIcon.Draw(spriteBatch, inventory.Items[slot], Shift(cell), GridIconPadding);
                }

                // Number keys 1-8 jump the cursor to the matching slot.
                Vector2 numberPosition = new Vector2(cell.X + SlotNumberInset, cell.Y + SlotNumberInset);
                DrawText(spriteBatch, (slot + 1).ToString(), numberPosition, FadedTextColor);
            }

            bool cursorOn = (int)(gameTime.TotalGameTime.TotalSeconds * CursorBlinksPerSecond) % 2 == 0;

            if (inventory.SelectedItem != null && cursorOn)
            {
                Rectangle cursor = InventoryScreenLayout.SlotBounds(inventory.SelectedIndex);
                cursor.Inflate(CursorMargin, CursorMargin);
                DrawBorder(spriteBatch, cursor, CursorColor, CursorThickness);
            }
        }

        private void DrawSupplies(SpriteBatch spriteBatch)
        {
            DrawSection(spriteBatch, InventoryScreenLayout.SuppliesSection, "SUPPLIES");

            DrawMapIcon(spriteBatch, SupplyIconBounds(0), inventory.HaveMap);
            DrawSupplyText(spriteBatch, 0, "MAP", inventory.HaveMap ? "YES" : "NO", inventory.HaveMap);

            DrawSupplyIcon(spriteBatch, 1, compassTexture, CompassHUD.IconSource, Color.White * OwnedOpacity(inventory.HaveCompass));
            DrawSupplyText(spriteBatch, 1, "COMPASS", inventory.HaveCompass ? "YES" : "NO", inventory.HaveCompass);

            DrawSupplyIcon(spriteBatch, 2, rupeeTexture, RupeeHUD.IconSource, Color.White);
            DrawSupplyText(spriteBatch, 2, "RUPEES", "x " + player.RupeeCount, true);

            DrawSupplyIcon(spriteBatch, 3, bombTexture, null, Color.White);
            DrawSupplyText(spriteBatch, 3, "BOMBS", "x " + player.BombCount, true);

            DrawSupplyIcon(spriteBatch, 4, keyTexture, null, Color.White);
            DrawSupplyText(spriteBatch, 4, "KEYS", "x " + inventory.KeyCount(LockType.Keyhole), true);

            DrawSupplyIcon(spriteBatch, 5, keyTexture, null, DiamondKeyTint);
            DrawSupplyText(spriteBatch, 5, "DIAMOND KEYS", "x " + inventory.KeyCount(LockType.Diamond), true);
        }

        private void DrawMap(SpriteBatch spriteBatch, GameTime gameTime, MapHUD map, int level)
        {
            Rectangle section = InventoryScreenLayout.MapSection;
            DrawSection(spriteBatch, section, "LEVEL " + level + " MAP");

            int top = section.Y + InventoryScreenLayout.ContentOffsetY;
            Point topRight = new Point(section.Center.X + map.Size.X / 2, top + slideOffset);
            map.Draw(spriteBatch, gameTime, inventory.HaveMap, inventory.HaveCompass, topRight);

            if (!inventory.HaveMap)
            {
                DrawCenteredText(spriteBatch, "BUY THE MAP TO SEE EVERY ROOM", section.Center.X,
                    top + map.Size.Y + LineGap, FadedTextColor, 1f, section.Width - TextPadding * 2);
            }
        }

        private void DrawControlsHint(SpriteBatch spriteBatch)
        {
            string hint = "ARROWS, 1-8 OR CLICK: CHOOSE    "
                + KeyName(controls.InventoryKey) + " OR " + KeyName(controls.PauseKey) + ": CLOSE";

            DrawCenteredText(spriteBatch, hint, ScreenScaler.VirtualWidth / 2, FooterY, FadedTextColor, 1f,
                ScreenScaler.VirtualWidth - FooterMargin * 2);
        }

        // Supplies list helpers.

        private static Rectangle SupplyIconBounds(int row)
        {
            Rectangle section = InventoryScreenLayout.SuppliesSection;

            return new Rectangle(
                section.X + SupplyInset,
                section.Y + InventoryScreenLayout.ContentOffsetY + row * SupplyRowPitch,
                SupplyIconSize,
                SupplyIconSize);
        }

        private void DrawSupplyIcon(SpriteBatch spriteBatch, int row, Texture2D texture, Rectangle? source, Color tint)
        {
            spriteBatch.Draw(texture, Shift(SupplyIconBounds(row)), source, tint);
        }

        // There is no map sprite, so the map is drawn as a small parchment with lines of ink.
        private void DrawMapIcon(SpriteBatch spriteBatch, Rectangle bounds, bool owned)
        {
            float opacity = OwnedOpacity(owned);
            FillRect(spriteBatch, bounds, ParchmentColor * opacity);

            for (int line = 1; line <= MapIconLineCount; line++)
            {
                Rectangle ink = new Rectangle(
                    bounds.X + MapIconInkInset,
                    bounds.Y + line * MapIconLineSpacing,
                    bounds.Width - MapIconInkInset * 2,
                    MapIconLineThickness);

                FillRect(spriteBatch, ink, InkColor * opacity);
            }
        }

        // The label on the left of the row and the value lined up on the right.
        private void DrawSupplyText(SpriteBatch spriteBatch, int row, string label, string value, bool owned)
        {
            Rectangle icon = SupplyIconBounds(row);
            Rectangle section = InventoryScreenLayout.SuppliesSection;
            Color color = owned ? TextColor : FadedTextColor;
            float y = icon.Center.Y - font.LineSpacing / 2f;
            float valueX = section.Right - SupplyInset - font.MeasureString(value).X;

            DrawText(spriteBatch, label, new Vector2(icon.Right + SupplyTextGap, y), color);
            DrawText(spriteBatch, value, new Vector2(valueX, y), color);
        }

        // Map and compass rows are faded until the player has them.
        private static float OwnedOpacity(bool owned)
        {
            return owned ? 1f : MissingOpacity;
        }

        // Shared drawing helpers. They take open-screen positions and apply the slide offset.

        private Rectangle Shift(Rectangle bounds)
        {
            return new Rectangle(bounds.X, bounds.Y + slideOffset, bounds.Width, bounds.Height);
        }

        private void FillRect(SpriteBatch spriteBatch, Rectangle bounds, Color color)
        {
            spriteBatch.Draw(pixel, Shift(bounds), color);
        }

        private void DrawBorder(SpriteBatch spriteBatch, Rectangle bounds, Color color, int thickness)
        {
            FillRect(spriteBatch, new Rectangle(bounds.X, bounds.Y, bounds.Width, thickness), color);
            FillRect(spriteBatch, new Rectangle(bounds.X, bounds.Bottom - thickness, bounds.Width, thickness), color);
            FillRect(spriteBatch, new Rectangle(bounds.X, bounds.Y, thickness, bounds.Height), color);
            FillRect(spriteBatch, new Rectangle(bounds.Right - thickness, bounds.Y, thickness, bounds.Height), color);
        }

        private void DrawPanel(SpriteBatch spriteBatch, Rectangle bounds, Color fill)
        {
            FillRect(spriteBatch, bounds, fill);
            DrawBorder(spriteBatch, bounds, BorderColor, BorderThickness);
        }

        private void DrawSection(SpriteBatch spriteBatch, Rectangle section, string heading)
        {
            DrawPanel(spriteBatch, section, PanelColor);
            DrawCenteredText(spriteBatch, heading, section.Center.X, section.Y + HeadingOffsetY, TitleColor, 1f,
                section.Width - TextPadding * 2);
        }

        private void DrawText(SpriteBatch spriteBatch, string text, Vector2 position, Color color, float scale = 1f)
        {
            Vector2 shifted = new Vector2((int)position.X, (int)position.Y + slideOffset);
            Vector2 shadow = shifted + new Vector2(ShadowOffset, ShadowOffset);

            spriteBatch.DrawString(font, text, shadow, ShadowColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, shifted, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        // Centers text on centerX, shrinking it if it is wider than maxWidth.
        private void DrawCenteredText(SpriteBatch spriteBatch, string text, int centerX, int y, Color color,
            float scale = 1f, float maxWidth = float.MaxValue)
        {
            float width = font.MeasureString(text).X * scale;

            if (width > maxWidth)
            {
                scale *= maxWidth / width;
                width = maxWidth;
            }

            DrawText(spriteBatch, text, new Vector2(centerX - width / 2f, y), color, scale);
        }

        private static string KeyName(Keys key)
        {
            return key.ToString().ToUpperInvariant();
        }
    }
}
