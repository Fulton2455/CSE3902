using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
