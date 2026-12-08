
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal class FireScrollDart : FireScrollBase
    {
        private const int ManaCost = 8;
        private const float Cooldown = 2f;
        private const int FireballType = 2;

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
