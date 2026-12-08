using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
