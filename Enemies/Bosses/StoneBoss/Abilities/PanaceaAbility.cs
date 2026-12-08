using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
