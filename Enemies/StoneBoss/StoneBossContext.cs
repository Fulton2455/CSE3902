using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    /// <summary>
    /// Everything the stone boss's abilities need to know about the fight: the boss's own mana pool
    /// and stat modifiers, a per-frame snapshot of the situation (used for scoring), and helpers
    /// for firing projectiles. Owned and refreshed by StoneBossAI.
    /// </summary>
    internal sealed class StoneBossContext
    {
        // The boss plays by the player's rules: same mana pool and regeneration rate.
        public const float MaxMana = 100f;
        public const float ManaRegenPerSecond = 4f;

        private const float MuzzleDistance = 70f;
        private const float ProjectileThreatRange = 380f;

        private readonly fireballManager fireballs;
        private IReadOnlyList<BossAbility> abilities = new List<BossAbility>();

        // Used to tell whether a player projectile is getting closer to the boss.
        private Dictionary<object, float> lastDistances = new Dictionary<object, float>();
        private Dictionary<object, float> currentDistances = new Dictionary<object, float>();

        public Enemy Boss { get; private set; }
        public Player Player { get; private set; }

        public float Mana = MaxMana;

        /// <summary>Mana offensive items must leave untouched so defensive items stay usable.</summary>
        public float ManaReserve;

        // Situation snapshot, refreshed every frame.
        public Vector2 PlayerCenter { get; private set; }
        public float Distance { get; private set; }
        public float HealthFraction { get; private set; }
        public float PlayerSpeed { get; private set; }
        public bool PlayerIsSwinging { get; private set; }
        public bool ProjectileIncoming { get; private set; }

        // Stat modifiers, combined into Boss.Buffs by RefreshStats().
        public float DeckSpeedMultiplier = 1f;
        public float SwordSpeedMultiplier = 1f;
        public float DeckDamageBonus;
        public float SwordDamageBonus;

        public StoneBossContext(fireballManager fireballs)
        {
            this.fireballs = fireballs;
        }

        public void SetAbilities(IReadOnlyList<BossAbility> abilities)
        {
            this.abilities = abilities;
        }

        public void Refresh(Enemy boss, Player player, float elapsedSeconds)
        {
            Boss = boss;
            Player = player;

            PlayerCenter = player.Bounds.Center.ToVector2();
            Distance = Vector2.Distance(boss.Position, PlayerCenter);
            HealthFraction = boss.MaxHealth > 0 ? (float)boss.Health / boss.MaxHealth : 0f;
            PlayerSpeed = player.Velocity.Length();
            PlayerIsSwinging = player.IsAttacking;

            Mana = Math.Min(MaxMana, Mana + ManaRegenPerSecond * elapsedSeconds);
            ProjectileIncoming = DetectIncomingProjectile();
        }

        /// <summary>Clamps the stat modifiers and pushes them onto the boss.</summary>
        public void RefreshStats()
        {
            Mana = MathHelper.Clamp(Mana, 0f, MaxMana);
            DeckSpeedMultiplier = MathHelper.Clamp(DeckSpeedMultiplier, 0.6f, 1.6f);
            DeckDamageBonus = MathHelper.Clamp(DeckDamageBonus, -1f, 2f);

            Boss.Buffs.SpeedMultiplier = DeckSpeedMultiplier * SwordSpeedMultiplier;
            Boss.Buffs.DamageBonus = DeckDamageBonus + SwordDamageBonus;
        }

        public bool CanAffordOffense(int manaCost)
        {
            return Mana - manaCost >= ManaReserve;
        }

        /// <summary>True if the boss owns an ability of this type and can use it right now.</summary>
        public bool IsAbilityUsable<T>() where T : BossAbility
        {
            foreach (BossAbility ability in abilities)
            {
                if (ability is T && ability.CanUse(this))
                    return true;
            }
            return false;
        }

        public void FireAt(int fireballType, Vector2 target, bool hostileToPlayer)
        {
            Vector2 toTarget = target - Boss.Position;
            if (toTarget == Vector2.Zero)
                return;

            toTarget.Normalize();
            Vector2 muzzle = Boss.Position + toTarget * MuzzleDistance;

            Vector2 direction = target - muzzle;
            if (direction == Vector2.Zero)
                direction = toTarget;

            fireballs.createFireball(fireballType, muzzle, direction, hostileToPlayer);
        }

        public void FireInDirection(int fireballType, Vector2 direction, bool hostileToPlayer)
        {
            if (direction == Vector2.Zero)
                return;

            direction.Normalize();
            Vector2 muzzle = Boss.Position + direction * MuzzleDistance;
            fireballs.createFireball(fireballType, muzzle, direction, hostileToPlayer);
        }

        private bool DetectIncomingProjectile()
        {
            bool incoming = false;
            currentDistances.Clear();

            foreach (Fireball fireball in fireballs.Fireballs)
            {
                if (fireball.IsHostile || !fireball.IsActive)
                    continue;

                if (TrackProjectile(fireball, fireball.Bounds))
                    incoming = true;
            }

            foreach (Fireball2 fireball2 in fireballs.Fireballs2)
            {
                if (fireball2.IsHostile || !fireball2.IsActive)
                    continue;

                if (TrackProjectile(fireball2, fireball2.Bounds))
                    incoming = true;
            }

            Dictionary<object, float> swap = lastDistances;
            lastDistances = currentDistances;
            currentDistances = swap;

            return incoming;
        }

        private bool TrackProjectile(object projectile, Rectangle bounds)
        {
            float distance = Vector2.Distance(bounds.Center.ToVector2(), Boss.Position);
            currentDistances[projectile] = distance;

            return distance <= ProjectileThreatRange
                && lastDistances.TryGetValue(projectile, out float previous)
                && distance < previous;
        }
    }
}
