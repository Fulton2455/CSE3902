using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    /// <summary>Owns and updates temporary boss-created arena hazards.</summary>
    internal sealed class EnemyHazardManager
    {
        private readonly List<BossShockwave> shockwaves = new List<BossShockwave>();
        private readonly List<StoneBossArenaStrike> stoneStrikes = new List<StoneBossArenaStrike>();
        private readonly Texture2D pixel;
        private readonly Player player;
        private Rectangle movementBounds;

        public EnemyHazardManager(Texture2D pixel, Player player)
        {
            this.pixel = pixel;
            this.player = player;
        }

        public void SetMovementBounds(Rectangle bounds) => movementBounds = bounds;

        public void CreateShockwave(Vector2 position, float radius, float duration, int damage)
        {
            shockwaves.Add(new BossShockwave(position, radius, duration, damage, pixel));
        }

        public void CreateStoneArenaAttack(Vector2 target)
        {
            Vector2[] offsets =
            {
                Vector2.Zero,
                new Vector2(-145f, 90f),
                new Vector2(145f, -90f)
            };

            foreach (Vector2 offset in offsets)
            {
                Vector2 position = ClampStrikePosition(target + offset);
                stoneStrikes.Add(new StoneBossArenaStrike(position, pixel));
            }
        }

        private Vector2 ClampStrikePosition(Vector2 position)
        {
            position.X = MathHelper.Clamp(position.X, movementBounds.Left + 80f, movementBounds.Right - 80f);
            position.Y = MathHelper.Clamp(position.Y, movementBounds.Top + 80f, movementBounds.Bottom - 80f);
            return position;
        }

        public void Update(GameTime gameTime)
        {
            foreach (BossShockwave shockwave in shockwaves)
                shockwave.Update(gameTime, player);
            shockwaves.RemoveAll(shockwave => shockwave.IsFinished);

            foreach (StoneBossArenaStrike strike in stoneStrikes)
                strike.Update(gameTime, player);
            stoneStrikes.RemoveAll(strike => strike.IsFinished);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (BossShockwave shockwave in shockwaves)
                shockwave.draw(spriteBatch);
            foreach (StoneBossArenaStrike strike in stoneStrikes)
                strike.Draw(spriteBatch);
        }
    }
}
