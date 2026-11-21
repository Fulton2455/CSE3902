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

        private Iitem item;
        private Action<Iitem> onKeep;
        private Action<Iitem> onDiscard;
        private bool previousKeep;
        private bool previousDiscard;
        private int discardReward;

        public bool IsOpen { get; private set; }

        public ItemConfirmationWindow(Texture2D pixel, SpriteFont font)
        {
            this.pixel = pixel;
            this.font = font;
        }

        /// <summary>Opens the window for the given item. Exactly one callback fires when the player chooses.</summary>
        public void Open(Iitem item, Action<Iitem> onKeep, Action<Iitem> onDiscard, int discardReward = 0)
        {
            this.discardReward = discardReward;
            this.item = item;
            this.onKeep = onKeep;
            this.onDiscard = onDiscard;
            IsOpen = true;

            // Treat keys already held when the window opens as "previously pressed"
            // so the click/keypress that opened it can't instantly choose an option.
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

        private void Resolve(Action<Iitem> callback)
        {
            Iitem chosen = item;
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

            Rectangle box = new Rectangle(300, 785, 1220, 340);
            // Color * float scales alpha correctly for premultiplied blending. Lower PanelOpacity for more see-through.
            spriteBatch.Draw(pixel, box, new Color(15, 15, 25) * PanelOpacity);
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, 4), Color.Goldenrod);
            spriteBatch.DrawString(font, "CHEST FOUND AN ITEM", new Vector2(box.X + 28, box.Y + 18), Color.Gold);
            spriteBatch.DrawString(font, item.Name, new Vector2(box.X + 35, box.Y + 90), Color.LightGreen);
            spriteBatch.DrawString(font, "1. Keep it", new Vector2(box.X + 35, box.Y + 170), Color.White);
            string discardText = discardReward > 0
                ? "2. Discard it  (+" + discardReward + " rupees)"
                : "2. Discard it";
            spriteBatch.DrawString(font, discardText, new Vector2(box.X + 35, box.Y + 225), Color.White);
            spriteBatch.DrawString(font, "Press 1 to keep or 2 to discard.",
                new Vector2(box.X + 35, box.Bottom - 55), Color.LightGray);
        }
    }
}
