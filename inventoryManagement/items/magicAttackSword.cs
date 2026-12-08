using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace _3902sprint0
{
    internal class MagicAttackSword : IItem
    {
        private const int DamageBoost = 1;
        public bool IsOffCooldown => true;

        private Player swordPlayer;
        private float manaDrainTimer = 0f;
        private const float ManaDrainInterval = 1f;
        private const int ManaDrainAmount = 2;

        public string Name { get; set; }

        public bool ToggleOff = true;
        public Texture2D Texture { get; }

        public MagicAttackSword(Texture2D texture)
        {
            Name = "Magic Attack Sword";
            Texture = RedTint.CreateCopy(texture);
        }

        public void CooldownReset()
        {
            Deactivate();
        }
        public void ResetToggle()
        {
            Deactivate();
        }

        public void Update(GameTime gameTime)
        {
            if (!ToggleOff && swordPlayer != null)
            {
                manaDrainTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

                while (manaDrainTimer >= ManaDrainInterval)
                {
                    manaDrainTimer -= ManaDrainInterval;
                    swordPlayer.mana -= ManaDrainAmount;
                }

                if (swordPlayer.mana <= 0)
                {
                    swordPlayer.mana = 0;
                    Deactivate();
                }
            }
        }

        public void ApplyEffect(Player player)
        {
            if (ToggleOff)
            {
                if (player.mana < ManaDrainAmount)
                {
                    EffectMessage.Show("Out of Mana!", Color.LightGray);
                    return;
                }

                player.damage += DamageBoost;
                ToggleOff = false;
                swordPlayer = player;
                manaDrainTimer = 0f;
                SoundManager.PlaySwordSwing();
            }
            else
            {
                Deactivate();
            }
        }

        private void Deactivate()
        {
            if (!ToggleOff && swordPlayer != null)
            {
                swordPlayer.damage -= DamageBoost;
            }

            ToggleOff = true;
            swordPlayer = null;
            manaDrainTimer = 0f;
        }

        public void Use(Player player, GameTime gameTime)
        {
            ApplyEffect(player);
        }
    }
}
