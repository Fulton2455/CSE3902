using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
