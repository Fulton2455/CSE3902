using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
