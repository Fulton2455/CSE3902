using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class InvulnerableEffect : ICardEffect
    {
        public void Apply(Player player)
        {
            player.becomeInvulnerable();
            EffectMessage.Show("Invulnerable!", Color.Gold);
        }
    }
}
