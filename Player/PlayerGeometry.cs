using Microsoft.Xna.Framework;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Pure hitbox and world-limit math. Has no dependency on Player.
    internal static class PlayerGeometry
    {
        private const int WorldWidth = 1820;
        private const int WorldHeight = 1280;
        private const int InsetLeft = 32;
        private const int InsetRight = 32;
        private const int InsetTop = 16;
        private const int InsetBottom = 0;
        private const int SwordRange = 70;
        private const int SwordWidth = 80;

        public static Rectangle BodyBounds(Vector2 location, int width, int height)
        {
            return new Rectangle(
                (int)location.X + InsetLeft,
                (int)location.Y + InsetTop,
                width - InsetLeft - InsetRight,
                height - InsetTop - InsetBottom);
        }

        public static Rectangle SwordBounds(Rectangle body, Facing facing)
        {
            switch (facing)
            {
                case Facing.Right: return new Rectangle(body.Right, body.Center.Y - SwordWidth / 2, SwordRange, SwordWidth);
                case Facing.Left: return new Rectangle(body.Left - SwordRange, body.Center.Y - SwordWidth / 2, SwordRange, SwordWidth);
                case Facing.Down: return new Rectangle(body.Center.X - SwordWidth / 2, body.Bottom, SwordWidth, SwordRange);
                default: return new Rectangle(body.Center.X - SwordWidth / 2, body.Top - SwordRange, SwordWidth, SwordRange);
            }
        }

        public static Vector2 ClampToWorld(Vector2 location, int width, int height)
        {
            location.X = MathHelper.Clamp(location.X, 0, WorldWidth - width);
            location.Y = MathHelper.Clamp(location.Y, 0, WorldHeight - height);
            return location;
        }
    }
}
