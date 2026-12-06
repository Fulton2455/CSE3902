using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _3902sprint0
{
    public class AchievementsListRenderer
    {
        private const int ListWidth = 520;
        private const int RowPadding = 8;
        private const int SectionGap = 16;
        private const int WheelNotch = 120;

        private const double FreshVisitSeconds = 0.25;

        private static readonly Color RowColor = Color.White * 0.08f;
        private static readonly Color UnlockedColor = Color.Gold;
        private static readonly Color LockedColor = Color.Gray;

        private readonly Texture2D pixel;
        private readonly SpriteFont font;

        private int firstRow;
        private int previousWheel;
        private long lastDrawTimestamp;

        public AchievementsListRenderer(Texture2D pixel, SpriteFont font)
        {
            this.pixel = pixel;
            this.font = font;
        }

        public void Draw(SpriteBatch spriteBatch, Point screenSize, AchievementManager achievements)
        {
            int rowHeight = font.LineSpacing + RowPadding * 2;

            int top = (int)MenuLayout.TitleTop(screenSize) + font.LineSpacing + SectionGap;
            int bottom = MenuLayout.ButtonBounds(screenSize, 0, 1).Top - SectionGap;

            int rowsFit = Math.Max(1, (bottom - font.LineSpacing - top) / rowHeight);
            int total = achievements.Definitions.Count;
            int maxFirstRow = Math.Max(0, total - rowsFit);

            ApplyScroll(maxFirstRow);

            int x = screenSize.X / 2 - ListWidth / 2;
            int index = 0;
            int unlockedCount = 0;

            foreach (var def in achievements.Definitions)
            {
                bool unlocked = achievements.IsUnlocked(def.Id);
                if (unlocked)
                    unlockedCount++;

                int slot = index - firstRow;
                index++;

                if (slot < 0 || slot >= rowsFit)
                    continue;

                DrawRow(spriteBatch, new Rectangle(x, top + slot * rowHeight, ListWidth, rowHeight - 4),
                    def.Title, unlocked);
            }

            string summary = unlockedCount + " of " + total + " unlocked";
            if (maxFirstRow > 0)
                summary += "  (scroll for more)";

            Vector2 summarySize = font.MeasureString(summary);
            spriteBatch.DrawString(font, summary,
                new Vector2(screenSize.X / 2f - summarySize.X / 2f, bottom - font.LineSpacing),
                Color.LightGray);
        }

        private void DrawRow(SpriteBatch spriteBatch, Rectangle row, string title, bool unlocked)
        {
            spriteBatch.Draw(pixel, row, RowColor);

            Color color = unlocked ? UnlockedColor : LockedColor;
            spriteBatch.DrawString(font, title,
                new Vector2(row.X + RowPadding, row.Y + RowPadding), color);

            string status = unlocked ? "UNLOCKED" : "LOCKED";
            Vector2 statusSize = font.MeasureString(status);
            spriteBatch.DrawString(font, status,
                new Vector2(row.Right - RowPadding - statusSize.X, row.Y + RowPadding), color);
        }

        private void ApplyScroll(int maxFirstRow)
        {
            int wheel = Mouse.GetState().ScrollWheelValue;

            long now = Stopwatch.GetTimestamp();
            double secondsSinceLastDraw = (now - lastDrawTimestamp) / (double)Stopwatch.Frequency;
            lastDrawTimestamp = now;

            if (secondsSinceLastDraw > FreshVisitSeconds)
            {
                firstRow = 0;
                previousWheel = wheel;
            }

            int notches = (wheel - previousWheel) / WheelNotch;
            if (notches != 0)
            {
                firstRow -= notches;
                previousWheel += notches * WheelNotch;
            }

            firstRow = Math.Clamp(firstRow, 0, maxFirstRow);
        }
    }
}