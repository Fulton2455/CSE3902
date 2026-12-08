using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    /// <summary>
    /// Temporary status effects an enemy can have (the stone boss borrows these from the
    /// player's items). Owned by Enemy, which consults it when taking damage, moving and drawing.
    /// </summary>
    public class EnemyBuffs
    {
        private float invulnerableTimer;
        private float invisibleTimer;

        public int ShieldHealth { get; private set; }
        public float SpeedMultiplier { get; set; } = 1f;
        public float DamageBonus { get; set; }

        public bool IsInvulnerable => invulnerableTimer > 0f;
        public bool IsInvisible => invisibleTimer > 0f;
        public bool HasShield => ShieldHealth > 0;

        public void Update(GameTime gameTime)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (invulnerableTimer > 0f)
                invulnerableTimer = Math.Max(0f, invulnerableTimer - elapsed);

            if (invisibleTimer > 0f)
                invisibleTimer = Math.Max(0f, invisibleTimer - elapsed);
        }

        public void GrantInvulnerability(float seconds)
        {
            invulnerableTimer = Math.Max(invulnerableTimer, seconds);
        }

        public void GrantInvisibility(float seconds)
        {
            invisibleTimer = Math.Max(invisibleTimer, seconds);
        }

        public void GrantShield(int amount)
        {
            ShieldHealth = Math.Max(ShieldHealth, amount);
        }

        /// <summary>
        /// Runs incoming damage through invulnerability and the shield (same order the player uses).
        /// Returns the damage that actually gets through to health.
        /// </summary>
        public int AbsorbDamage(int amount)
        {
            if (amount <= 0)
                return amount;

            if (IsInvulnerable)
                return 0;

            if (ShieldHealth > 0)
            {
                int absorbed = Math.Min(ShieldHealth, amount);
                ShieldHealth -= absorbed;
                amount -= absorbed;
            }

            return amount;
        }

        /// <summary>Colour the sprite is multiplied by so the active effect is visible.</summary>
        public Color GetTint()
        {
            if (IsInvisible)
                return Color.White * 0.35f;

            if (IsInvulnerable)
                return Color.Gold;

            if (HasShield)
                return Color.CornflowerBlue;

            return Color.White;
        }
    }
}
