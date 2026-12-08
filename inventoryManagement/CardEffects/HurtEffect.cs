using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class HurtEffect : ICardEffect
    {
        private readonly int amount;

        public HurtEffect(int amount)
        {
            this.amount = amount;
        }

        public void Apply(Player player)
        {
            player.TakeDamage(amount);
            EffectMessage.Show($"-{amount} Health", Color.Red);
        }
    }
}
