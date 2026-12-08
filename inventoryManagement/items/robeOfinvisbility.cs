using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3902sprint0
{
    internal class RobeOfInvisibility : IItem
    {
        private const float CooldownDuration = 10f;
        private float timeSinceUse = CooldownDuration;

        private const int ManaCost = 10;



        public string Name { get; set; }

        public bool FirstUse = true;
        public Texture2D Texture { get; }
        public bool IsOffCooldown => timeSinceUse >= CooldownDuration;
        public RobeOfInvisibility(Texture2D texture)
        {
            Name = "Robe of Invisibility";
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

            player.becomeInvisible();
            player.mana -= ManaCost;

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
            if (!IsOffCooldown || player.mana < ManaCost)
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
