using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    public class AchievementsListRenderer
    {
        private const int ListWidth = 520;
        private const int RowPadding = 8;
        private const int SectionGap = 16;

        private static readonly Color RowColor = Color.White * 0.08f;
        private static readonly Color UnlockedColor = Color.Gold;
        private static readonly Color LockedColor = Color.Gray;

        private readonly Texture2D pixel;
        private readonly SpriteFont font;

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
            int rowsFit = Math.Max(0, (bottom - font.LineSpacing - top) / rowHeight);

            int x = screenSize.X / 2 - ListWidth / 2;
            int shown = 0;
            int total = 0;
            int unlockedCount = 0;

            foreach (var def in achievements.Definitions)
            {
                total++;
                bool unlocked = achievements.IsUnlocked(def.Id);
                if (unlocked)
                    unlockedCount++;

                if (shown >= rowsFit)
                    continue;

                var row = new Rectangle(x, top + shown * rowHeight, ListWidth, rowHeight - 4);
                spriteBatch.Draw(pixel, row, RowColor);

                Color color = unlocked ? UnlockedColor : LockedColor;
                spriteBatch.DrawString(font, def.Title,
                    new Vector2(row.X + RowPadding, row.Y + RowPadding), color);

                string status = unlocked ? "UNLOCKED" : "LOCKED";

                Vector2 statusSize = font.MeasureString(status);
                spriteBatch.DrawString(font, status,
                    new Vector2(row.Right - RowPadding - statusSize.X, row.Y + RowPadding), color);

                shown++;
            }

            string summary = unlockedCount + " of " + total + " unlocked";
            if (total > shown)
                summary += "  (showing " + shown + ")";

            Vector2 summarySize = font.MeasureString(summary);
            spriteBatch.DrawString(font, summary,
                new Vector2(screenSize.X / 2f - summarySize.X / 2f, bottom - font.LineSpacing),
                Color.LightGray);
        }
    }
}