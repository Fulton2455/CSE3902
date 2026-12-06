// Connor Fulton
using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    // Conversions between the eight-way Direction and vectors.
    internal static class DirectionMath
    {
        // Compass order starting at "right", clockwise on screen (y grows downward).
        private static readonly Direction[] Sectors =
        {
            Direction.Right, Direction.DownRight, Direction.Down, Direction.DownLeft,
            Direction.Left, Direction.UpLeft, Direction.Up, Direction.UpRight
        };

        public static Vector2 ToVector(Direction direction)
        {
            Vector2 vector;
            switch (direction)
            {
                case Direction.Up: vector = new Vector2(0, -1); break;
                case Direction.UpRight: vector = new Vector2(1, -1); break;
                case Direction.Right: vector = new Vector2(1, 0); break;
                case Direction.DownRight: vector = new Vector2(1, 1); break;
                case Direction.Down: vector = new Vector2(0, 1); break;
                case Direction.DownLeft: vector = new Vector2(-1, 1); break;
                case Direction.Left: vector = new Vector2(-1, 0); break;
                case Direction.UpLeft: vector = new Vector2(-1, -1); break;
                default: return Vector2.Zero;
            }

            vector.Normalize();
            return vector;
        }

        public static Direction FromVector(Vector2 vector)
        {
            float degrees = MathHelper.ToDegrees((float)Math.Atan2(vector.Y, vector.X));
            if (degrees < 0)
                degrees += 360;

            int sector = (int)Math.Floor((degrees + 22.5f) / 45f) % Sectors.Length;
            return Sectors[sector];
        }
    }
}