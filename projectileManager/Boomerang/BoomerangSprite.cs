using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    public class BoomerangSprite : ISprite
    {
        public const int Size = 48;       
        private const float SpinSpeed = 18f;    

        private Texture2D texture;
        private Vector2 location;            
        private float rotation;
        private bool isActive;

        public Texture2D Texture => texture;
        public Vector2 Location => location;
        public float Rotation => rotation;
        public bool IsActive => isActive;

        public void Initialize(Texture2D texture)
        {
            this.texture = texture;
        }

        public void SetLocation(Vector2 location)
        {
            this.location = location;
        }

        public void activate()
        {
            isActive = true;
            rotation = 0f;
        }

        public void deactivate()
        {
            isActive = false;
        }

        public void UpdateSprite(GameTime gameTime)
        {
            if (!isActive) return;
            rotation += SpinSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            rotation %= MathHelper.TwoPi;
        }

        public Rectangle GetSourceRectangle()
        {
            return new Rectangle(0, 0, texture.Width, texture.Height);
        }

        public Rectangle GetDestinationRectangle()
        {
            return new Rectangle(
                (int)location.X - Size / 2,
                (int)location.Y - Size / 2,
                Size,
                Size
            );
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            BoomerangDrawer.Draw(spriteBatch, this);
        }
    }
}
