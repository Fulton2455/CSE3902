using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class ManaEffect : ICardEffect
    {
        private readonly int amount;

        public ManaEffect(int amount)
        {
            this.amount = amount;
        }

        public void Apply(Player player)
        {
            player.mana += amount;
            Color color = amount > 0 ? Color.CornflowerBlue : Color.OrangeRed;
            EffectMessage.Show($"{amount:+0;-0} Mana", color);
        }
    }
}
