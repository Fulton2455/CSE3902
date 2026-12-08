using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal static class RedTint
    {
        // Lower values make the sprite redder (1 = original colors)
        private const float GreenBlueScale = 0.75f;

        // Returns a tinted copy and leaves the source texture unchanged
        public static Texture2D CreateCopy(Texture2D source)
        {
            Color[] pixels = new Color[source.Width * source.Height];
            source.GetData(pixels);

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i].G = (byte)(pixels[i].G * GreenBlueScale);
                pixels[i].B = (byte)(pixels[i].B * GreenBlueScale);
            }

            Texture2D tinted = new Texture2D(source.GraphicsDevice, source.Width, source.Height);
            tinted.SetData(pixels);
            return tinted;
        }
    }
}
