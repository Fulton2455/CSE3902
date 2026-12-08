using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3902sprint0
{
    internal class PanaceaBottle : IItem
    {
        private const int HealAmount = 10;
        private const int RestoredMana = 100;
        private const float CooldownDuration = 30f;
        private float timeSinceUse = CooldownDuration;

        private const int ManaRequired = 20;



        public string Name { get; set; }

        public bool FirstUse = true;
        public Texture2D Texture { get; }
        public bool IsOffCooldown => timeSinceUse >= CooldownDuration;
        public PanaceaBottle(Texture2D texture)
        {
            Name = "Panacea Bottle";
            Texture = texture;

        }
        public void CooldownReset()
        {

            timeSinceUse = CooldownDuration;
        }
        public void ResetToggle()
        {

        }

        public void ApplyEffect(Player player)
        {

            player.heal(HealAmount);
            player.mana = RestoredMana;

        }


        public void Update(GameTime gameTime)
        {
            timeSinceUse += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timeSinceUse > CooldownDuration)
            {
                timeSinceUse = CooldownDuration;
            }
        }

        public void Use(Player player, GameTime gameTime)
        {
            if (!IsOffCooldown || player.mana < ManaRequired)
            {
                EffectMessage.Show("Out of Mana!", Color.LightGray);
                return;
            }

            if (timeSinceUse >= CooldownDuration)
            {
                ApplyEffect(player);
                timeSinceUse = 0f;
            }
        }

    }
}
