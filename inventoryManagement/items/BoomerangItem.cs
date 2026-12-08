using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal class BoomerangItem : Iitem
    {
        private const int ManaCost = 12;

        private readonly BoomerangManager boomerangManager;

        public string Name { get; set; } = "Boomerang";
        public Texture2D Texture { get; }

        public bool IsOffCooldown => boomerangManager.CanThrow;

        public BoomerangItem(Texture2D texture, BoomerangManager boomerangManager)
        {
            Texture = texture;
            this.boomerangManager = boomerangManager;
        }

        public static Vector2 GetPlayerCenter(Player player)
        {
            return player.Bounds.Center.ToVector2();
        }

        public void Use(Player player, GameTime gameTime)
        {
            if (!IsOffCooldown) return;   

            if (player.mana < ManaCost)
            {
                EffectMessage.Show("Out of Mana!", Color.LightGray);
                return;
            }

            ApplyEffect(player);
            player.mana -= ManaCost;
        }

        public void ApplyEffect(Player player)
        {
            boomerangManager.Throw(GetPlayerCenter(player), player.AimDirection);
        }

        public void Update(GameTime gameTime) { }
        public void cooldownReset() { boomerangManager.Clear(); }
        public void resetToggle() { }
    }
}