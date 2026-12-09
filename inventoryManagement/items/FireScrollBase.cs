using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal abstract class FireScrollBase : IItem
    {
        private const int CenterOffsetY = 40;

        protected float timeSinceUse;
        protected float cooldownDuration;

        protected int manaCost;
        protected ProjectileType fireballType;

        protected fireballManager fireballManager;

        public string Name { get; set; }
        public Texture2D Texture { get; }

        public bool IsOffCooldown => timeSinceUse >= cooldownDuration;

        protected FireScrollBase(
            Texture2D texture,
            fireballManager fireballManager,
            int manaCost,
            ProjectileType fireballType,
            float cooldown,
            string name)
        {
            Texture = texture;
            this.fireballManager = fireballManager;
            this.manaCost = manaCost;
            this.fireballType = fireballType;
            cooldownDuration = cooldown;
            timeSinceUse = cooldown;
            Name = name;
        }

        public void CooldownReset()
        {
            timeSinceUse = cooldownDuration;
        }

        public void ResetToggle()
        {
        }

        public void ApplyEffect(Player player)
        {
            Vector2 playerCenter = new Vector2(
                player.Location.X,
                player.Location.Y + CenterOffsetY
            );

            fireballManager.Create(
                fireballType,
                playerCenter,
                player.AimDirection,
                false
            );
        }

        public void Update(GameTime gameTime)
        {
            timeSinceUse += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timeSinceUse > cooldownDuration)
            {
                timeSinceUse = cooldownDuration;
            }
        }

        public void Use(Player player, GameTime gameTime)
        {
            if (!IsOffCooldown || player.mana < manaCost)
            {
                EffectMessage.Show("Out of Mana!", Color.LightGray);
                return;
            }

            ApplyEffect(player);
            player.mana -= manaCost;
            timeSinceUse = 0f;
        }
    }
}
