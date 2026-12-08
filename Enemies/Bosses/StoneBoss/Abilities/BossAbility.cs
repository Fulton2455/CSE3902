using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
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
}
