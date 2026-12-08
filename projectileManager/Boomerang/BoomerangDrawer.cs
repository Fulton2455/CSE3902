using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    public static class BoomerangDrawer
    {
        public static void Draw(SpriteBatch spriteBatch, BoomerangSprite sprite)
        {
            if (!sprite.IsActive) return;

            Rectangle source = sprite.GetSourceRectangle();
            Vector2 origin = new Vector2(source.Width / 2f, source.Height / 2f);
            Vector2 scale = new Vector2(
                (float)BoomerangSprite.Size / source.Width,
                (float)BoomerangSprite.Size / source.Height
            );

            spriteBatch.Draw(
                sprite.Texture,
                sprite.Location,      
                source,
                Color.White,
                sprite.Rotation,
                origin,
                scale,
                SpriteEffects.None,
                0f
            );
        }
    }
}
