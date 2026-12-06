// Connor Fulton
using Microsoft.Xna.Framework;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // An enemy's position and velocity, and moving them through the room without entering solid tiles.
    // Knows nothing about animation or health.
    internal sealed class EnemyMotion
    {
        private const float RestSpeedSquared = 0.001f;

        private readonly Room room;
        private readonly Rectangle movementBounds;
        private readonly int size;
        private readonly IEnemyTileInteraction tileInteraction;

        private Vector2 position;
        private Vector2 velocity;

        public Vector2 Position => position;
        public Vector2 Velocity => velocity;

        public EnemyMotion(EnemyPlacement placement, int size, IEnemyTileInteraction tileInteraction)
        {
            position = placement.Position;
            room = placement.Room;
            movementBounds = placement.MovementBounds;
            this.size = size;
            this.tileInteraction = tileInteraction;
        }

        public void Stop()
        {
            velocity = Vector2.Zero;
        }

        public void Accelerate(Vector2 direction, float acceleration, float maxSpeed, float seconds)
        {
            direction.Normalize();
            velocity += direction * acceleration * seconds;

            if (velocity.Length() > maxSpeed)
            {
                velocity.Normalize();
                velocity *= maxSpeed;
            }
        }

        public void SlowDown(float acceleration, float seconds)
        {
            float slowdown = acceleration * seconds;

            if (velocity.Length() <= slowdown)
                velocity = Vector2.Zero;
            else
                velocity -= Vector2.Normalize(velocity) * slowdown;
        }

        // Moves at a fixed speed toward a target (a leap). Returns true if blocked and brought to rest.
        public bool LeapTowards(Vector2 target, float speed, float seconds)
        {
            Vector2 direction = target - position;
            if (direction == Vector2.Zero)
            {
                velocity = Vector2.Zero;
                return false;
            }

            direction.Normalize();
            velocity = direction * speed;
            return Advance(seconds);
        }

        // Applies the velocity one axis at a time. Returns true if a wall stopped the enemy completely.
        public bool Advance(float seconds)
        {
            Vector2 delta = velocity * seconds;
            bool stoppedX = TryMove(new Vector2(delta.X, 0));
            bool stoppedY = TryMove(new Vector2(0, delta.Y));
            return stoppedX || stoppedY;
        }

        public void KeepInsideBounds()
        {
            float half = size / 2f;
            position = new Vector2(
                MathHelper.Clamp(position.X, movementBounds.Left + half, movementBounds.Right - half),
                MathHelper.Clamp(position.Y, movementBounds.Top + half, movementBounds.Bottom - half));
        }

        private bool TryMove(Vector2 delta)
        {
            if (delta == Vector2.Zero)
                return false;

            Vector2 attempted = position + delta;
            var attemptedBounds = new Rectangle(
                (int)(attempted.X - size / 2f), (int)(attempted.Y - size / 2f), size, size);

            if (EnemyCollision.CanEnter(room, attemptedBounds, Vector2.Normalize(delta), tileInteraction))
            {
                position = attempted;
                return false;
            }

            if (delta.X != 0) velocity.X = 0;
            if (delta.Y != 0) velocity.Y = 0;

            if (velocity.LengthSquared() >= RestSpeedSquared)
                return false;

            velocity = Vector2.Zero;
            return true;
        }
    }
}