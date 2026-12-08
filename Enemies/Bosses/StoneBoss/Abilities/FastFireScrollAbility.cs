using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
