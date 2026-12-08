using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
