using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
