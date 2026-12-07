using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    public class PlayerMovement
    {
        private readonly Player p;

        public PlayerMovement(Player player)
        {
            p = player;
        }

        public float GetTerrainAcceleration()
        {
            p.Terrain.getTerainEffect(p);
            return p.Terrain.Acceleration;
        }

        public void Move(GameTime gameTime, Vector2 movementDirection)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float acceleration = GetTerrainAcceleration();

            if (movementDirection != Vector2.Zero)
                Accelerate(movementDirection, acceleration, deltaTime);
            else
                ApplyFriction(acceleration, deltaTime);

            Vector2 delta = p.Velocity * deltaTime;
            MoveAxis(new Vector2(delta.X, 0));
            MoveAxis(new Vector2(0, delta.Y));

            ApplyRoomEffects();
        }

        public void MoveAxis(Vector2 delta)
        {
            if (delta == Vector2.Zero)
                return;

            Vector2 attemptedLocation = p.Location + delta;
            Rectangle attemptedBounds = p.GetBoundsAt(attemptedLocation);

            if (p.currentRoom == null || p.currentRoom.CanEnter(attemptedBounds, Vector2.Normalize(delta), p.inventory))
            {
                p.Location = attemptedLocation;
                return;
            }

            if (delta.X != 0) p.Velocity.X = 0;
            if (delta.Y != 0) p.Velocity.Y = 0;
        }

        private void Accelerate(Vector2 direction, float acceleration, float deltaTime)
        {
            p.Velocity += direction * acceleration * deltaTime;

            if (p.Velocity.Length() > p.Speed)
                p.Velocity = Vector2.Normalize(p.Velocity) * p.Speed;
        }

        private void ApplyFriction(float acceleration, float deltaTime)
        {
            if (p.Velocity.Length() <= 0)
                return;

            float friction = acceleration * deltaTime;
            p.Velocity -= Vector2.Normalize(p.Velocity) * friction;

            if (p.Velocity.Length() < friction)
                p.Velocity = Vector2.Zero;
        }

        private void ApplyRoomEffects()
        {
            if (p.currentRoom == null)
                return;

            p.currentRoom.ApplyHazards(p.Bounds, p);
            p.currentRoom.CheckStairs(p.Bounds);
        }
    }
}
