using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class HealEffect : ICardEffect
    {
        private readonly int amount;

        public HealEffect(int amount)
        {
            this.amount = amount;
        }

        public void Apply(Player player)
        {
            player.heal(amount);
            EffectMessage.Show($"+{amount} Health", Color.LimeGreen);
        }
    }
}
