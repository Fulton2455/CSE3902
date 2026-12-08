using Microsoft.Xna.Framework;
using System;

namespace _3902sprint0
{
    internal abstract class FireballEffect : ICardEffect
    {
        private const int CenterOffsetY = 40;
        private static readonly Random rng = new Random();
        private readonly fireballManager fireballManager;

        protected FireballEffect(fireballManager fireballManager)
        {
            this.fireballManager = fireballManager;
        }

        public abstract void Apply(Player player);

        protected static Vector2 PlayerCenter(Player player)
        {
            return new Vector2(player.Location.X, player.Location.Y + CenterOffsetY);
        }

        protected void ShootRandom(int count, int fireballType, bool hostile, Vector2 origin)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (float)(rng.NextDouble() * MathHelper.TwoPi);
                Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));

                fireballManager.createFireball(fireballType, origin, direction, hostile);
            }
        }
    }
}
