using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    /// <summary>Telegraphed falling-stone hazard used by the stone boss.</summary>
    internal sealed class StoneBossArenaStrike
    {
        private const float WarningDuration = 0.85f;
        private const float ImpactDuration = 0.28f;
        private const float Radius = 72f;
        private const int Damage = 2;

        private readonly Vector2 position;
        private readonly Texture2D pixel;
        private float timer = WarningDuration;
        private bool impacted;
        private bool finished;

        public bool IsFinished => finished;

        public StoneBossArenaStrike(Vector2 position, Texture2D pixel)
        {
            this.position = position;
            this.pixel = pixel;
        }

        public void Update(GameTime gameTime, Player player)
        {
            if (finished)
                return;

            timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (!impacted && timer <= 0f)
            {
                impacted = true;
                if (player != null && !player.IsDead && CircleIntersects(player.Bounds))
                {
                    player.TakeDamage(Damage);
                }
                timer = ImpactDuration;
            }
            else if (impacted && timer <= 0f)
            {
                finished = true;
            }
        }

        private bool CircleIntersects(Rectangle bounds)
        {
            float closestX = MathHelper.Clamp(position.X, bounds.Left, bounds.Right);
            float closestY = MathHelper.Clamp(position.Y, bounds.Top, bounds.Bottom);
            Vector2 closest = new Vector2(closestX, closestY);
            return Vector2.Distance(position, closest) <= Radius;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (pixel == null || finished)
                return;

            if (!impacted)
            {
                float pulse = 0.75f + 0.25f * (float)Math.Sin(timer * 16f);
                DrawCircle(spriteBatch, position, Radius, Color.OrangeRed * pulse, 32, 3f);
                DrawLine(spriteBatch, position + new Vector2(-12, 0), position + new Vector2(12, 0), Color.OrangeRed * pulse, 2f);
                DrawLine(spriteBatch, position + new Vector2(0, -12), position + new Vector2(0, 12), Color.OrangeRed * pulse, 2f);
            }
            else
            {
                float scale = 1f + (ImpactDuration - timer) * 2f;
                Rectangle rock = new Rectangle((int)(position.X - 28 * scale), (int)(position.Y - 28 * scale), (int)(56 * scale), (int)(56 * scale));
                spriteBatch.Draw(pixel, rock, Color.Gray * 0.85f);
                DrawCircle(spriteBatch, position, Radius * scale, Color.DarkOrange * 0.7f, 32, 4f);
            }
        }

        private void DrawCircle(SpriteBatch spriteBatch, Vector2 center, float radius, Color color, int segments, float thickness)
        {
            float step = MathHelper.TwoPi / segments;
            for (int i = 0; i < segments; i++)
            {
                float a = i * step;
                float b = (i + 1) * step;
                Vector2 start = center + new Vector2((float)Math.Cos(a), (float)Math.Sin(a)) * radius;
                Vector2 end = center + new Vector2((float)Math.Cos(b), (float)Math.Sin(b)) * radius;
                DrawLine(spriteBatch, start, end, color, thickness);
            }
        }

        private void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness)
        {
            Vector2 delta = end - start;
            float length = delta.Length();
            if (length <= 0f)
                return;
            spriteBatch.Draw(pixel, start, null, color, (float)Math.Atan2(delta.Y, delta.X), Vector2.Zero, new Vector2(length, thickness), SpriteEffects.None, 0f);
        }
    }
}
