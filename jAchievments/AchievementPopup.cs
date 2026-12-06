using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    /// <summary>
    /// The "Achievement Unlocked!" banner. It listens to the tracker's Unlocked event,
    /// queues what it hears, and shows one banner at a time. It never asks the tracker
    /// to do anything, so it is purely presentation.
    /// </summary>
    public class AchievementPopup
    {
        private const float VisibleSeconds = 3.5f;
        private const float SlideSeconds = 0.35f;
        private const int Margin = 12;
        private const int Padding = 12;
        private const int BorderThickness = 2;
        private const string Header = "Achievement Unlocked!";

        private static readonly Color BackgroundColor = new Color(20, 20, 20) * 0.9f;

        private readonly Queue<AchievementDefinition> pending = new();
        private readonly Texture2D pixel;
        private readonly SpriteFont font;
        private readonly Rectangle screenArea;

        private AchievementDefinition current;
        private float elapsed;

        public AchievementPopup(
            AchievementTracker tracker,
            Texture2D pixel,
            SpriteFont font,
            Rectangle screenArea)
        {
            this.pixel = pixel;
            this.font = font;
            this.screenArea = screenArea;

            tracker.Unlocked += pending.Enqueue;
        }

        /// <summary>Call every frame, including while menus are open, so timers keep running.</summary>
        public void Update(GameTime gameTime)
        {
            if (current == null)
            {
                if (pending.Count == 0)
                    return;

                current = pending.Dequeue();
                elapsed = 0f;
            }

            elapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (elapsed >= VisibleSeconds)
                current = null;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (current == null)
                return;

            Rectangle box = GetBox();
            DrawFrame(spriteBatch, box);
            DrawText(spriteBatch, box);
        }

        /// <summary>Sizes the box to its text and slides it in from, then back out below, the screen.</summary>
        private Rectangle GetBox()
        {
            float textWidth = Math.Max(
                font.MeasureString(Header).X,
                Math.Max(
                    font.MeasureString(current.Title).X,
                    font.MeasureString(current.Description).X));

            int width = (int)textWidth + Padding * 2;
            int height = font.LineSpacing * 3 + Padding * 2;

            float slideIn = MathHelper.Clamp(elapsed / SlideSeconds, 0f, 1f);
            float slideOut = MathHelper.Clamp((VisibleSeconds - elapsed) / SlideSeconds, 0f, 1f);
            float t = Math.Min(slideIn, slideOut);

            int shownY = screenArea.Bottom - height - Margin;
            int hiddenY = screenArea.Bottom + Margin;

            return new Rectangle(
                screenArea.Center.X - width / 2,
                (int)MathHelper.Lerp(hiddenY, shownY, t),
                width,
                height);
        }

        private void DrawFrame(SpriteBatch spriteBatch, Rectangle box)
        {
            spriteBatch.Draw(pixel, box, BackgroundColor);

            Color border = Color.Gold;
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, BorderThickness), border);
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Bottom - BorderThickness, box.Width, BorderThickness), border);
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, BorderThickness, box.Height), border);
            spriteBatch.Draw(pixel, new Rectangle(box.Right - BorderThickness, box.Y, BorderThickness, box.Height), border);
        }

        private void DrawText(SpriteBatch spriteBatch, Rectangle box)
        {
            int left = box.X + Padding;
            int top = box.Y + Padding;
            int line = font.LineSpacing;

            spriteBatch.DrawString(font, Header, new Vector2(left, top), Color.Gold);
            spriteBatch.DrawString(font, current.Title, new Vector2(left, top + line), Color.White);
            spriteBatch.DrawString(font, current.Description, new Vector2(left, top + line * 2), Color.LightGray);
        }
    }
}