using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class InvisibleEffect : ICardEffect
    {
        public void Apply(Player player)
        {
            player.becomeInvisible();
            EffectMessage.Show("Invisible!", Color.LightGray);
        }
    }
}
