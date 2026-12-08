// Connor Fulton
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0.Environment.Pickups
{
    // The dungeon's goal item. Bobs gently until the player touches it.
    public class RelicPickup
    {
        private const int DrawSize = 64;
        private const float BobHeight = 6f;
        private const float BobSpeed = 3f;

        private readonly Texture2D texture;
        private readonly Vector2 center;

        public bool Collected { get; private set; }
        public Rectangle Bounds => new Rectangle(
            (int)center.X - DrawSize / 2, (int)center.Y - DrawSize / 2, DrawSize, DrawSize);

        public RelicPickup(Texture2D texture, Vector2 center)
        {
            this.texture = texture;
            this.center = center;
        }

        // True only on the frame the relic is picked up.
        public bool TryCollect(Rectangle collectorBounds)
        {
            if(Collected)
                Achievements.RelicCollected();
            if (Collected || !Bounds.Intersects(collectorBounds))
                return false;

            Collected = true;
            return true;
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
        {
            if (Collected)
                return;

            float bob = (float)Math.Sin(gameTime.TotalGameTime.TotalSeconds * BobSpeed) * BobHeight;
            Rectangle destination = Bounds;
            destination.Y += (int)bob;
            spriteBatch.Draw(texture, destination, Color.White);
        }
    }
}