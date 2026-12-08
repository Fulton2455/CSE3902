using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class SpeedEffect : ICardEffect
    {
        private readonly int amount;

        public SpeedEffect(int amount)
        {
            this.amount = amount;
        }

        public void Apply(Player player)
        {
            player.Speed += amount;
            Color color = amount > 0 ? Color.Cyan : Color.Red;
            EffectMessage.Show($"{amount:+0;-0} Speed", color);
        }
    }
}
