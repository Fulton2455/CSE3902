using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    /// <summary>
    /// AI for the four statues in the stone boss room. Does nothing while dormant, plays a short
    /// awakening sequence when the boss wakes it, then hands control to a ChaserEnemyAI.
    /// </summary>
    public class StatueEnemyAI : IEnemyAI, IAwakenable
    {
        private enum StatueState
        {
            Dormant,
            Awakening,
            Awake
        }

        private const float AwakenDuration = 1.2f;

        private readonly ChaserEnemyAI chaserAI = new ChaserEnemyAI();

        private StatueState state = StatueState.Dormant;
        private float awakenTimer;

        public bool IsPaused => state != StatueState.Awake || chaserAI.IsPaused;
        public bool IsDormant => state != StatueState.Awake;
        public bool IsAwakening => state == StatueState.Awakening;

        public float AwakenProgress
        {
            get
            {
                switch (state)
                {
                    case StatueState.Dormant:
                        return 0f;
                    case StatueState.Awakening:
                        return 1f - awakenTimer / AwakenDuration;
                    default:
                        return 1f;
                }
            }
        }

        public void Awaken()
        {
            if (state != StatueState.Dormant)
                return;

            state = StatueState.Awakening;
            awakenTimer = AwakenDuration;
        }

        public void Update(Enemy enemy, Player player, GameTime gameTime, float terrainAcceleration)
        {
            switch (state)
            {
                case StatueState.Dormant:
                    enemy.StopMovement();
                    break;

                case StatueState.Awakening:
                    enemy.StopMovement();
                    awakenTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (awakenTimer <= 0f)
                    {
                        awakenTimer = 0f;
                        state = StatueState.Awake;
                    }
                    break;

                default:
                    chaserAI.Update(enemy, player, gameTime, terrainAcceleration);
                    break;
            }
        }
    }
}
