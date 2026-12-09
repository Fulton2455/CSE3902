
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal class FireScrollDart : FireScrollBase
    {
        private const int ManaCost = 8;
        private const float Cooldown = 2f;
        private const ProjectileType FireballType = ProjectileType.Fireball2;

        public FireScrollDart(
            Texture2D texture,
            fireballManager fireballManager)
            : base(
                texture,
                fireballManager,
                ManaCost,
                FireballType, Cooldown,
                "Fire Scroll Dart")
        {
        }
    }
}
