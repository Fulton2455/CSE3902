using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace _3902sprint0
{
    internal class MagicSword : IItem
    {
        private const int ActivationManaThreshold = 1;
        private const int SpeedBoost = 300;
        private const int AccelerationBoost = 2500;
        private const int DefaultAcceleration = 500;
        private const float SlowBoostedSpeed = 400f;
        private const float NormalBoostedSpeed = 500f;
        private const float FastBoostedSpeed = 900f;
        private float timeSinceUse = 0f;
        private const float CooldownDuration = 1.5f;
        public bool IsOffCooldown => true;

        private Player swordPlayer;
        private float manaDrainTimer = 0f;
        private const float ManaDrainInterval = 1f;
        private const int ManaDrainAmount = 2;

        public string Name { get; set; }

        public bool ToggleOff = true;
        public Texture2D Texture { get; }

        public MagicSword(Texture2D texture)
        {
            Name = "Magic Speed Sword";
            Texture = texture;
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
            timeSinceUse += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timeSinceUse > CooldownDuration)
            {
                timeSinceUse = CooldownDuration;
            }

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
                if (player.mana <= ActivationManaThreshold)
                {
                    EffectMessage.Show("Out of Mana!", Color.LightGray);
                    return;
                }

                player.Speed += SpeedBoost;
                player.Acceleration += AccelerationBoost;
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
                if (swordPlayer.Speed == SlowBoostedSpeed ||
                swordPlayer.Speed == NormalBoostedSpeed ||
                swordPlayer.Speed == FastBoostedSpeed)
                    swordPlayer.Speed -= SpeedBoost;
                swordPlayer.Speed = swordPlayer.getTerrainspeed();
                swordPlayer.Acceleration = DefaultAcceleration;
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