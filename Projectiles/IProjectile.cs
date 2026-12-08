// Connor Fulton
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Anything the projectile manager can launch, update, draw and clean up.
    public interface IProjectile
    {
        bool IsFinished { get; }
        void Launch(Vector2 position, Vector2 direction, bool isHostile);
        void Update(GameTime gameTime);
        void Draw(SpriteBatch spriteBatch);
    }

    public enum ProjectileType
    {
        Fireball = 1,
        Fireball2 = 2,
        Acid = 3
    }
}