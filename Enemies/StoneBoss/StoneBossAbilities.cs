using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    /// <summary>
    /// One thing the stone boss can do with a player item. Each concrete ability mirrors an item
    /// in inventoryManagement/items (same mana cost, same cooldown, same basic effect) but acts on
    /// the boss instead of the Player, so using it never touches the player's own mana/cooldowns.
    /// </summary>
    internal abstract class BossAbility
    {
        protected float cooldownRemaining;

        public abstract int ManaCost { get; }
        protected abstract float CooldownTime { get; }

        /// <summary>How long the boss winds up before the effect happens (the player's window to react).</summary>
        public abstract float CastTime { get; }
        public abstract BossAnimation CastAnimation { get; }

        /// <summary>Defensive abilities are what the boss keeps a mana reserve for.</summary>
        public virtual bool IsDefensive => false;

        public virtual bool IsReady(StoneBossContext context)
        {
            return cooldownRemaining <= 0f;
        }

        public bool CanUse(StoneBossContext context)
        {
            return IsReady(context) && context.Mana >= ManaCost;
        }

        public virtual void Update(StoneBossContext context, float elapsedSeconds)
        {
            if (cooldownRemaining > 0f)
                cooldownRemaining = Math.Max(0f, cooldownRemaining - elapsedSeconds);
        }

        public void Use(StoneBossContext context)
        {
            context.Mana -= ManaCost;
            cooldownRemaining = CooldownTime;
            Apply(context);
        }

        /// <summary>How much the boss wants to use this right now. 0 (or less) means "no".</summary>
        public abstract float Score(StoneBossContext context);

        protected abstract void Apply(StoneBossContext context);
    }

    // ------------------------------------------------------------------ toggles

    /// <summary>The player's swords are toggles that drain mana over time; so are the boss's.</summary>
    internal abstract class ToggleAbility : BossAbility
    {
        private const float ManaDrainPerSecond = 2f;

        public bool IsActive { get; private set; }

        public override int ManaCost => 0;
        protected override float CooldownTime => 0f;
        public override float CastTime => 0.4f;
        public override BossAnimation CastAnimation => BossAnimation.Summon;

        public override bool IsReady(StoneBossContext context)
        {
            return !IsActive;
        }

        public override void Update(StoneBossContext context, float elapsedSeconds)
        {
            base.Update(context, elapsedSeconds);

            if (!IsActive)
                return;

            context.Mana -= ManaDrainPerSecond * elapsedSeconds;
            if (context.Mana <= 0f)
            {
                context.Mana = 0f;
                Deactivate(context);
                return;
            }

            if (ShouldTurnOff(context))
                Deactivate(context);
        }

        protected override void Apply(StoneBossContext context)
        {
            IsActive = true;
            OnActivated(context);
        }

        private void Deactivate(StoneBossContext context)
        {
            IsActive = false;
            OnDeactivated(context);
        }

        protected abstract bool ShouldTurnOff(StoneBossContext context);
        protected abstract void OnActivated(StoneBossContext context);
        protected abstract void OnDeactivated(StoneBossContext context);
    }

    /// <summary>Mirrors MagicSword: a haste toggle. Used to close a gap, dropped once the boss is in reach.</summary>
    internal sealed class SpeedSwordAbility : ToggleAbility
    {
        private const float HasteMultiplier = 2f;

        public override float Score(StoneBossContext context)
        {
            if (context.Distance < 320f || context.Mana < 40f)
                return 0f;

            return 40f;
        }

        protected override bool ShouldTurnOff(StoneBossContext context)
        {
            return context.Distance < 170f || context.Mana < 8f;
        }

        protected override void OnActivated(StoneBossContext context)
        {
            context.SwordSpeedMultiplier = HasteMultiplier;
        }

        protected override void OnDeactivated(StoneBossContext context)
        {
            context.SwordSpeedMultiplier = 1f;
        }
    }

    /// <summary>Mirrors MagicSword2: +1 melee damage toggle. Only worth running while the player is close.</summary>
    internal sealed class AttackSwordAbility : ToggleAbility
    {
        public override float Score(StoneBossContext context)
        {
            if (context.Distance > 260f || context.Mana < 35f)
                return 0f;

            return 50f;
        }

        protected override bool ShouldTurnOff(StoneBossContext context)
        {
            return context.Distance > 480f || context.Mana < 8f;
        }

        protected override void OnActivated(StoneBossContext context)
        {
            context.SwordDamageBonus = 1f;
        }

        protected override void OnDeactivated(StoneBossContext context)
        {
            context.SwordDamageBonus = 0f;
        }
    }

    // ------------------------------------------------------------------ projectiles

    /// <summary>Mirrors fireScroll: slower explosive fireball (type 1). 12 mana, 3s cooldown.</summary>
    internal sealed class FireScrollAbility : BossAbility
    {
        public override int ManaCost => 12;
        protected override float CooldownTime => 3f;
        public override float CastTime => 0.7f;
        public override BossAnimation CastAnimation => BossAnimation.Spit;

        public override float Score(StoneBossContext context)
        {
            if (context.Distance < 160f || context.Distance > 750f)
                return 0f;

            if (!context.CanAffordOffense(ManaCost))
                return 0f;

            // The slow fireball is easy to sidestep, so it's the weaker pick against a moving player.
            return context.PlayerSpeed > 150f ? 25f : 40f;
        }

        protected override void Apply(StoneBossContext context)
        {
            context.FireAt(1, context.PlayerCenter, true);
        }
    }

    /// <summary>Mirrors fireScroll2: fast fireball (type 2). 8 mana, 3s cooldown.</summary>
    internal sealed class FastFireScrollAbility : BossAbility
    {
        public override int ManaCost => 8;
        protected override float CooldownTime => 3f;
        public override float CastTime => 0.7f;
        public override BossAnimation CastAnimation => BossAnimation.Spit;

        public override float Score(StoneBossContext context)
        {
            if (context.Distance < 160f || context.Distance > 800f)
                return 0f;

            if (!context.CanAffordOffense(ManaCost))
                return 0f;

            // The fast fireball is the better pick against a moving player.
            return context.PlayerSpeed > 150f ? 45f : 30f;
        }

        protected override void Apply(StoneBossContext context)
        {
            context.FireAt(2, context.PlayerCenter, true);
        }
    }

    // ------------------------------------------------------------------ defence

    /// <summary>Mirrors shieldOfInvulnerability: 3s of invulnerability. 20 mana, 10s cooldown.</summary>
    internal sealed class InvulnerabilityAbility : BossAbility
    {
        private const float Duration = 3f;

        public override int ManaCost => 20;
        protected override float CooldownTime => 10f;
        public override float CastTime => 0.25f;
        public override BossAnimation CastAnimation => BossAnimation.Summon;
        public override bool IsDefensive => true;

        public override float Score(StoneBossContext context)
        {
            bool danger = context.ProjectileIncoming
                || (context.PlayerIsSwinging && context.Distance <= 200f);

            if (!danger)
                return 0f;

            // Only worth the long cooldown once the boss is actually hurting.
            return context.HealthFraction < 0.6f ? 85f : 0f;
        }

        protected override void Apply(StoneBossContext context)
        {
            context.Boss.Buffs.GrantInvulnerability(Duration);
        }
    }

    /// <summary>
    /// Mirrors RobeOfInvisibility: 3s of invisibility. 10 mana, 10s cooldown. On the boss, being invisible
    /// makes the player's fireballs pass straight through it, and it's the backup dodge when invulnerability
    /// isn't available.
    /// </summary>
    internal sealed class InvisibilityAbility : BossAbility
    {
        private const float Duration = 3f;

        public override int ManaCost => 10;
        protected override float CooldownTime => 10f;
        public override float CastTime => 0.25f;
        public override BossAnimation CastAnimation => BossAnimation.Summon;
        public override bool IsDefensive => true;

        public override float Score(StoneBossContext context)
        {
            if (!context.ProjectileIncoming)
                return 0f;

            if (context.IsAbilityUsable<InvulnerabilityAbility>())
                return 0f;

            return 60f;
        }

        protected override void Apply(StoneBossContext context)
        {
            context.Boss.Buffs.GrantInvisibility(Duration);
        }
    }

    /// <summary>
    /// Mirrors magicArmor: a 6 point shield. 15 mana. Like the item, its 15s cooldown only starts
    /// ticking once the shield has been broken.
    /// </summary>
    internal sealed class MagicArmorAbility : BossAbility
    {
        private const int ShieldAmount = 6;

        private bool shieldActive;

        public override int ManaCost => 15;
        protected override float CooldownTime => 15f;
        public override float CastTime => 0.5f;
        public override BossAnimation CastAnimation => BossAnimation.Summon;
        public override bool IsDefensive => true;

        public override bool IsReady(StoneBossContext context)
        {
            return !shieldActive && cooldownRemaining <= 0f;
        }

        public override void Update(StoneBossContext context, float elapsedSeconds)
        {
            if (shieldActive)
            {
                if (!context.Boss.Buffs.HasShield)
                {
                    shieldActive = false;
                    cooldownRemaining = CooldownTime;
                }
                return;
            }

            base.Update(context, elapsedSeconds);
        }

        public override float Score(StoneBossContext context)
        {
            bool danger = context.ProjectileIncoming || context.Distance < 350f;
            if (!danger)
                return 0f;

            return context.HealthFraction < 0.8f ? 65f : 45f;
        }

        protected override void Apply(StoneBossContext context)
        {
            shieldActive = true;
            context.Boss.Buffs.GrantShield(ShieldAmount);
        }
    }

    /// <summary>Mirrors PanaceaBottle: heal 6 and refill mana. Needs 20 mana to use, 30s cooldown.</summary>
    internal sealed class PanaceaAbility : BossAbility
    {
        private const int HealAmount = 6;

        public override int ManaCost => 20;
        protected override float CooldownTime => 30f;
        public override float CastTime => 0.8f;
        public override BossAnimation CastAnimation => BossAnimation.Summon;
        public override bool IsDefensive => true;

        public override float Score(StoneBossContext context)
        {
            return context.HealthFraction <= 0.4f ? 100f : 0f;
        }

        protected override void Apply(StoneBossContext context)
        {
            context.Boss.Heal(HealAmount);
            context.Mana = StoneBossContext.MaxMana;
        }
    }

    // ------------------------------------------------------------------ gamble

    /// <summary>
    /// Mirrors deckOfCards: the same 21 outcomes, translated to the boss's point of view.
    /// It's a gamble, so the AI only plays it with spare mana while healthy.
    /// </summary>
    internal sealed class DeckOfCardsAbility : BossAbility
    {
        private const int EffectCount = 21;

        private static readonly Random rng = new Random();

        public override int ManaCost => 8;
        protected override float CooldownTime => 1.5f;
        public override float CastTime => 0.5f;
        public override BossAnimation CastAnimation => BossAnimation.Summon;

        public override float Score(StoneBossContext context)
        {
            if (context.HealthFraction < 0.5f || context.Mana < 60f)
                return 0f;

            return 10f;
        }

        protected override void Apply(StoneBossContext context)
        {
            Enemy boss = context.Boss;
            SoundManager.PlaySwordSwing();

            switch (rng.Next(EffectCount))
            {
                case 0:
                case 19:
                    boss.Buffs.GrantInvulnerability(3f);
                    break;
                case 1:
                    context.Mana -= 10f;
                    break;
                case 2:
                    context.Mana += 12f;
                    break;
                case 3:
                    boss.Heal(3);
                    break;
                case 4:
                    boss.Heal(4);
                    break;
                case 5:
                    boss.Heal(5);
                    break;
                case 6:
                    boss.TakeDamage(1);
                    break;
                case 7:
                    boss.TakeDamage(2);
                    break;
                case 8:
                    context.DeckDamageBonus += 1f;
                    break;
                case 9:
                    context.DeckDamageBonus -= 0.5f;
                    break;
                case 10:
                    context.DeckDamageBonus += 0.5f;
                    break;
                case 11:
                    ShootRandom(context, 4, 2, true);
                    break;
                case 12:
                    // The player's "cursed" outcome fires hostile fireballs at the player themself.
                    // For the boss that means fireballs that hurt enemies, aimed at itself.
                    ShootRandom(context, 2, 1, false);
                    break;
                case 13:
                    ShootRandom(context, 3, 1, true);
                    break;
                case 14:
                    ShootRandom(context, 2, 2, true);
                    break;
                case 15:
                    ShootRandom(context, 6, 2, true);
                    break;
                case 16:
                case 18:
                    context.DeckSpeedMultiplier *= 1.25f;
                    break;
                case 17:
                    context.DeckSpeedMultiplier *= 0.8f;
                    break;
                case 20:
                    boss.Buffs.GrantInvisibility(3f);
                    break;
            }
        }

        private static void ShootRandom(StoneBossContext context, int count, int fireballType, bool hostileToPlayer)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (float)(rng.NextDouble() * MathHelper.TwoPi);
                Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
                context.FireInDirection(fireballType, direction, hostileToPlayer);
            }
        }
    }
}
