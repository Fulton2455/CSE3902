using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    /// <summary>Controls the stone boss's deliberate lurch-and-hold movement pattern.</summary>
    internal sealed class StoneBossMovementController
    {
        private const float MinimumStepTime = 0.4f;
        private const float MaximumStepTime = 0.85f;
        private const float MinimumHoldTime = 0.25f;
        private const float MaximumHoldTime = 0.55f;
        private const float StopDistance = 110f;
        private static readonly Random random = new Random();

        private bool isStepping;
        public bool IsStepping => isStepping;
        private float stepTimer = MinimumStepTime;

        public void Update(Enemy enemy, Vector2 target, float distance,
            GameTime gameTime, float terrainAcceleration)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            stepTimer -= elapsed;

            if (isStepping)
            {
                enemy.MoveInDirection(target - enemy.Position, gameTime, terrainAcceleration);
                if (stepTimer <= 0f)
                {
                    isStepping = false;
                    stepTimer = RandomHoldTime();
                    enemy.StopMovement();
                    enemy.FaceTowards(target);
                }
                return;
            }

            enemy.StopMovement();
            if (stepTimer <= 0f && distance > StopDistance)
            {
                isStepping = true;
                stepTimer = RandomStepTime();
            }
        }

        public void Reset()
        {
            isStepping = false;
            stepTimer = RandomHoldTime();
        }

        private static float RandomStepTime() =>
            MinimumStepTime + (float)random.NextDouble() * (MaximumStepTime - MinimumStepTime);

        private static float RandomHoldTime() =>
            MinimumHoldTime + (float)random.NextDouble() * (MaximumHoldTime - MinimumHoldTime);
    }
}
