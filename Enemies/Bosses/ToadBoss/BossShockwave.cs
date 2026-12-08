using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    /// <summary>Expanding circular hazard that damages a player once when its wave reaches them.</summary>
    public class BossShockwave
    {
        private const int SegmentCount = 96;
        private const float LineThickness = 3f;

        private readonly Vector2 center;
        private readonly float maximumRadius;
        private readonly float duration;
        private readonly int damage;
        private readonly Texture2D pixel;

        private float elapsedTime;
        private bool hasHitPlayer;
        private bool isFinished;

        public bool IsFinished => isFinished;

        public float Radius => MathHelper.Lerp(
            0f, maximumRadius, MathHelper.Clamp(elapsedTime / duration, 0f, 1f));

        public BossShockwave(Vector2 center, float maximumRadius, float duration, int damage, Texture2D pixel)
        {
            this.center = center;
            this.maximumRadius = maximumRadius;
            this.duration = Math.Max(duration, float.Epsilon);
            this.damage = damage;
            this.pixel = pixel;
        }

        public void Update(GameTime gameTime, Player player)
        {
            if (isFinished)
                return;

            float previousRadius = Radius;
            elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
            float currentRadius = Radius;

            CheckPlayerCollision(player, previousRadius, currentRadius);
            isFinished = elapsedTime >= duration;
        }

        private void CheckPlayerCollision(Player player, float previousRadius, float currentRadius)
        {
            if (hasHitPlayer || player == null || player.IsDead)
                return;

            GetPlayerDistanceRange(player.Bounds, out float nearestDistance, out float farthestDistance);
            bool waveCrossedPlayer = currentRadius >= nearestDistance && previousRadius <= farthestDistance;

            if (!waveCrossedPlayer)
                return;

            player.TakeDamage(damage);
            hasHitPlayer = true;
        }

        private void GetPlayerDistanceRange(Rectangle bounds, out float nearestDistance, out float farthestDistance)
        {
            Vector2 closestPoint = new Vector2(
                MathHelper.Clamp(center.X, bounds.Left, bounds.Right),
                MathHelper.Clamp(center.Y, bounds.Top, bounds.Bottom));

            nearestDistance = Vector2.Distance(center, closestPoint);
            farthestDistance = Math.Max(
                Math.Max(DistanceTo(bounds.Left, bounds.Top), DistanceTo(bounds.Right, bounds.Top)),
                Math.Max(DistanceTo(bounds.Left, bounds.Bottom), DistanceTo(bounds.Right, bounds.Bottom)));
        }

        private float DistanceTo(float x, float y)
        {
            return Vector2.Distance(center, new Vector2(x, y));
        }

        public void draw(SpriteBatch spriteBatch)
        {
            if (isFinished || pixel == null || Radius <= 0f)
                return;

            DrawWaveRing(spriteBatch, Radius);
        }

        private void DrawWaveRing(SpriteBatch spriteBatch, float radius)
        {
            float angleStep = MathHelper.TwoPi / SegmentCount;
            Color waveColor = Color.LimeGreen * 0.8f;

            for (int i = 0; i < SegmentCount; i++)
            {
                Vector2 start = PointOnCircle(i * angleStep, radius);
                Vector2 end = PointOnCircle((i + 1) * angleStep, radius);
                Vector2 difference = end - start;

                spriteBatch.Draw(
                    pixel,
                    start,
                    null,
                    waveColor,
                    (float)Math.Atan2(difference.Y, difference.X),
                    Vector2.Zero,
                    new Vector2(difference.Length(), LineThickness),
                    SpriteEffects.None,
                    0f);
            }
        }

        private Vector2 PointOnCircle(float angle, float radius)
        {
            return center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
        }
    }
}
