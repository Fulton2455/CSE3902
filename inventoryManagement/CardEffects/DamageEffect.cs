using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class DamageEffect : ICardEffect
    {
        private readonly float amount;

        public DamageEffect(float amount)
        {
            this.amount = amount;
        }

        public void Apply(Player player)
        {
            player.damage += amount; //will need reversing effect
            Color color = amount > 0 ? Color.Orange : Color.Red;
            EffectMessage.Show($"{amount:+0.#;-0.#} Damage", color);
        }
    }
}
