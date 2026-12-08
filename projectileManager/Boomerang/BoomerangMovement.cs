using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    public class BoomerangMovement
    {
        private const float ThrowSpeed = 1000f;
        private const float PullStrength = 6.25f; 
        private const float CatchRadius = 64f;  
        private const float MinCatchTime = 0.2f; 
        private const float MaxFlightTime = 3f; 
        private const float LostTime = 4f;

        public Vector2 Position { get; private set; } 
        public Vector2 Velocity { get; private set; }
        public bool IsReturning { get; private set; }
        public bool IsCaught { get; private set; }

        private float age;

        public bool IsExpired => age >= LostTime;

        public BoomerangMovement(Vector2 start, Vector2 aimDirection, Vector2 playerVelocity)
        {
            if (aimDirection == Vector2.Zero) aimDirection = Vector2.UnitX;
            aimDirection.Normalize();

            Position = start;
            Velocity = aimDirection * ThrowSpeed + playerVelocity;
        }

        public void Update(float dt, Vector2 playerCenter)
        {
            if (IsCaught) return;
            age += dt;

            Vector2 toPlayer = playerCenter - Position;

            if (age < MaxFlightTime)
            {
                Velocity += toPlayer * PullStrength * dt;
            }
            else if (toPlayer != Vector2.Zero)
            {
                Velocity = Vector2.Normalize(toPlayer) * ThrowSpeed;
            }

            Position += Velocity * dt;

            Vector2 offset = playerCenter - Position;
            if (Vector2.Dot(Velocity, offset) > 0f) IsReturning = true;

            if (age >= MinCatchTime && offset.Length() <= CatchRadius) IsCaught = true;
        }

    
        public void HitWall(Vector2 previous, bool blockedX, bool blockedY)
        {
            Position = new Vector2(
                blockedX ? previous.X : Position.X,
                blockedY ? previous.Y : Position.Y);

            Velocity = new Vector2(
                blockedX ? Velocity.X * -0.5f : Velocity.X,
                blockedY ? Velocity.Y * -0.5f : Velocity.Y);

            IsReturning = true;
        }
    }
}