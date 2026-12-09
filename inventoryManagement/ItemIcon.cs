// Erik Zhang
using System;

namespace _3902sprint0
{
    // Draws an item centered inside a box without stretching it, so tall sprites
    // such as the deck of cards keep their shape. Items that are recharging are
    // drawn faded. Used by both the HUD and the inventory screen.
    public static class ItemIcon
    {
        private const float RechargingOpacity = 0.35f;

        public static void Draw(SpriteBatch spriteBatch, IItem item, Rectangle box, int padding = 0)
        {
            Color tint = item.IsOffCooldown
                ? Color.White
                : Color.White * RechargingOpacity;

            Texture2D texture = item.Texture;
            int areaWidth = box.Width - padding * 2;
            int areaHeight = box.Height - padding * 2;

            float scale = Math.Min(
                (float)areaWidth / texture.Width,
                (float)areaHeight / texture.Height);

            int width = (int)(texture.Width * scale);
            int height = (int)(texture.Height * scale);

            Rectangle destination = new Rectangle(
                box.Center.X - width / 2,
                box.Center.Y - height / 2,
                width,
                height);

            spriteBatch.Draw(texture, destination, tint);
        }
    }
}
