// Connor Fulton
using Microsoft.Xna.Framework;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Where an enemy starts and the space it lives in.
    public sealed class EnemyPlacement
    {
        public Vector2 Position { get; }
        public Room Room { get; }
        public Rectangle MovementBounds { get; }

        public EnemyPlacement(Vector2 position, Room room, Rectangle movementBounds)
        {
            Position = position;
            Room = room;
            MovementBounds = movementBounds;
        }
    }
}