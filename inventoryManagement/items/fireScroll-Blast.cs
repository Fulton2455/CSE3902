using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal class FireScrollBlast : FireScrollBase
    {
        private const int ManaCost = 12;
        private const float Cooldown = 3f;
        private const int FireballType = 1;

        public FireScrollBlast(
            Texture2D texture,
            fireballManager fireballManager)
            : base(
                RedTint.CreateCopy(texture),
                fireballManager,
                ManaCost,
                FireballType, Cooldown,
                "Fire Scroll Blast")
        {
        }
    }
}
