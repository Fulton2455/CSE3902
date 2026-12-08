using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    internal class CursedFireballEffect : FireballEffect
    {
        private const int FireballCount = 1;
        private const int FireballType = 1;
        private const int SpawnOffset = 10;

        public CursedFireballEffect(fireballManager fireballManager)
            : base(fireballManager)
        {
        }

        public override void Apply(Player player)
        {
            ShootRandom(FireballCount, FireballType, true, player.Location + new Vector2(SpawnOffset, SpawnOffset));
            ShootRandom(FireballCount, FireballType, true, PlayerCenter(player));
            EffectMessage.Show("Cursed Fireballs!", Color.Red);
        }
    }
}
