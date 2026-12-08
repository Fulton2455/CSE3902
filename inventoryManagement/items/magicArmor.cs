
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal class MagicArmor : IItem
    {
        private const float CooldownDuration = 15f;
        private float timeSinceUse = CooldownDuration;

        private bool shieldActive = false;
        private Player shieldPlayer;

        private const int ManaCost = 15;
        public string Name { get; set; }
        public Texture2D Texture { get; }

        public bool IsOffCooldown => !shieldActive && timeSinceUse >= CooldownDuration;

        public MagicArmor(Texture2D texture)
        {
            Name = "Magic Armor";
            Texture = texture;
        }

        public void CooldownReset()
        {
            if (shieldPlayer != null)
            {
                shieldPlayer.RemoveShield();
            }

            shieldActive = false;
            shieldPlayer = null;
            timeSinceUse = CooldownDuration;
        }

        public void ApplyEffect(Player player)
        {
            player.ActivateShield();
            shieldPlayer = player;
            shieldActive = true;
            timeSinceUse = 0f;
            player.mana -= ManaCost;
        }
        public void ResetToggle()
        {

        }
        public void Update(GameTime gameTime)
        {
            if (shieldActive)
            {
                if (shieldPlayer == null || shieldPlayer.ShieldHealth <= 0)
                {
                    shieldActive = false;
                    shieldPlayer = null;
                    timeSinceUse = 0f;
                }

                return;
            }

            timeSinceUse += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timeSinceUse > CooldownDuration)
            {
                timeSinceUse = CooldownDuration;
            }
        }

        public void Use(Player player, GameTime gameTime)
        {
            if (!IsOffCooldown || player.mana < ManaCost)
            {
                EffectMessage.Show("Out of Mana!", Color.LightGray);
                return;
            }

            if (IsOffCooldown)
            {
                ApplyEffect(player);
            }
        }
    }
}
