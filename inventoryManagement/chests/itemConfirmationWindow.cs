using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _3902sprint0
{
    /// <summary>Popup shown when a chest rolls an item, asking the player to keep or discard it.</summary>
    public sealed class ItemConfirmationWindow
    {
        private readonly Texture2D pixel;
        private readonly SpriteFont font;

        // 0 = invisible, 1 = fully opaque.
        private const float PanelOpacity = 0.5f;

        private const int BoxX = 300;
        private const int BoxY = 785;
        private const int BoxWidth = 1220;
        private const int BoxHeight = 340;
        private const int BorderHeight = 4;
        private const int TitleOffsetX = 28;
        private const int TitleOffsetY = 18;
        private const int TextOffsetX = 35;
        private const int ItemNameOffsetY = 90;
        private const int KeepOffsetY = 170;
        private const int DiscardOffsetY = 225;
        private const int FooterHeight = 55;
        private static readonly Color PanelColor = new Color(15, 15, 25);

        private IItem item;
        private Action<IItem> onKeep;
        private Action<IItem> onDiscard;
        private bool previousKeep;
        private bool previousDiscard;
        private int discardReward;

        public bool IsOpen { get; private set; }

        public ItemConfirmationWindow(Texture2D pixel, SpriteFont font)
        {
            this.pixel = pixel;
            this.font = font;
        }

        public void Open(IItem item, Action<IItem> onKeep, Action<IItem> onDiscard, int discardReward = 0)
        {
            this.discardReward = discardReward;
            this.item = item;
            this.onKeep = onKeep;
            this.onDiscard = onDiscard;
            IsOpen = true;

            KeyboardState keys = Keyboard.GetState();
            previousKeep = IsKeepDown(keys);
            previousDiscard = IsDiscardDown(keys);
        }

        public void Update(GameTime gameTime)
        {
            if (!IsOpen) return;

            KeyboardState keys = Keyboard.GetState();
            bool keep = IsKeepDown(keys);
            bool discard = IsDiscardDown(keys);

            if (keep && !previousKeep)
                Resolve(onKeep);
            else if (discard && !previousDiscard)
                Resolve(onDiscard);

            previousKeep = keep;
            previousDiscard = discard;
        }

        private void Resolve(Action<IItem> callback)
        {
            IItem chosen = item;
            IsOpen = false;
            item = null;
            callback?.Invoke(chosen);
        }

        private static bool IsKeepDown(KeyboardState keys)
        {
            return keys.IsKeyDown(Keys.D1) || keys.IsKeyDown(Keys.NumPad1);
        }

        private static bool IsDiscardDown(KeyboardState keys)
        {
            return keys.IsKeyDown(Keys.D2) || keys.IsKeyDown(Keys.NumPad2);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!IsOpen || item == null) return;

            Rectangle box = new Rectangle(BoxX, BoxY, BoxWidth, BoxHeight);
            spriteBatch.Draw(pixel, box, PanelColor * PanelOpacity);
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, BorderHeight), Color.Goldenrod);
            spriteBatch.DrawString(font, "CHEST FOUND AN ITEM", new Vector2(box.X + TitleOffsetX, box.Y + TitleOffsetY), Color.Gold);
            spriteBatch.DrawString(font, item.Name, new Vector2(box.X + TextOffsetX, box.Y + ItemNameOffsetY), Color.LightGreen);
            spriteBatch.DrawString(font, "1. Keep it", new Vector2(box.X + TextOffsetX, box.Y + KeepOffsetY), Color.White);
            string discardText = discardReward > 0
                ? "2. Discard it  (+" + discardReward + " rupees)"
                : "2. Discard it";
            spriteBatch.DrawString(font, discardText, new Vector2(box.X + TextOffsetX, box.Y + DiscardOffsetY), Color.White);
            spriteBatch.DrawString(font, "Press 1 to keep or 2 to discard.",
                new Vector2(box.X + TextOffsetX, box.Bottom - FooterHeight), Color.LightGray);
        }
    }
}
