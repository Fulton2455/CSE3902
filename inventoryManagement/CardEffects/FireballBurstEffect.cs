using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class FireballBurstEffect : FireballEffect
    {
        private readonly int count;
        private readonly int fireballType;
        private readonly string message;

        public FireballBurstEffect(fireballManager fireballManager, int count, int fireballType, string message)
            : base(fireballManager)
        {
            this.count = count;
            this.fireballType = fireballType;
            this.message = message;
        }

        public override void Apply(Player player)
        {
            ShootRandom(count, fireballType, false, PlayerCenter(player));
            EffectMessage.Show(message, Color.OrangeRed);
        }
    }
}
