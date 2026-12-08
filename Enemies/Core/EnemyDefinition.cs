// Connor Fulton
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    public sealed class EnemyDefinition
    {
        public EnemyType Type { get; init; }
        public Texture2D SpriteSheet { get; init; }
        public int Size { get; init; }
        public int Health { get; init; }
        public int Damage { get; init; }
        public float MovementSpeed { get; init; }
        public float Acceleration { get; init; }
    }
}