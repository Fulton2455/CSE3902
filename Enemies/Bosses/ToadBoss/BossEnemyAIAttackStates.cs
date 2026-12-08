using Microsoft.Xna.Framework;
using System;

namespace _3902sprint0
{
    public partial class BossEnemyAI
    {
        private void updateTelegraph(Enemy enemy)
        {
            enemy.StopMovement();
            if (stateTimer <= 0f)
            {
                state = BossState.Leap;
                stateTimer = phase2 ? 0.45f : 0.55f;
                enemy.FaceTowards(leapTarget);
                enemy.PlayTimedAnimation(BossAnimation.Leap, stateTimer);
            }
        }

        private void updateLeap(Enemy enemy, Player player, GameTime gameTime, float acceleration)
        {
            float leapSpeed = phase2 ? 700f : 500f;
            enemy.LeapTowards(
                leapTarget,
                gameTime,
                leapSpeed);

            if (stateTimer <= 0f)
            {
                enemy.StopMovement();
                SoundManager.PlayExplosion();
                enemyManager.CreateBossShockwave(
                enemy.Position,
                phase2 ? 420f : 300f,
                2f,
                phase2 ? 3 : 2
                );

                EnterRecover(enemy, phase2 ? 0.35f : 0.7f);
            }
        }

        private void updateRecover(Enemy enemy)
        {
            enemy.StopMovement();

            if (stateTimer <= 0f)
            {
                enemy.EndTimedAnimation();
                state = BossState.Approach;
                stateTimer = phase2 ? 0.2f : 0.5f;
            }
        }

        private void EnterRecover(Enemy enemy, float duration)
        {
            state = BossState.Recover;
            stateTimer = duration;
            enemy.PlayTimedAnimation(BossAnimation.Recover, duration);
        }

        private void updateMelee(Enemy enemy, Player player)
        {
            enemy.StopMovement();

            if (stateTimer <= 0f)
            {
                float distance = Vector2.Distance(
                enemy.Position,
                player.Location);

                if (distance <= (phase2 ? 110f : 90f))
                {
                    player.TakeDamage(phase2 ? 4 : 3);
                }

                EnterRecover(enemy, phase2 ? 0.35f : 0.65f);
            }
        }

        private void updateAcidSpit(Enemy enemy, Player player)
        {
            enemy.StopMovement();

            if (stateTimer <= 0f)
            {
                Vector2 direction =
                player.Location - enemy.Position;

                if (direction != Vector2.Zero)
                {
                    direction.Normalize();

                    SoundManager.PlayFireballShoot();
                    fireballManager.Create(ProjectileType.Acid, enemy.Position, direction, true);
                }

                EnterRecover(enemy, phase2 ? 0.3f : 0.6f);
            }
        }

        private void updateSummon(Enemy enemy)
        {
            enemy.StopMovement();

            if (stateTimer <= 0f)
            {
                enemyManager.SpawnBossMinions(
                enemy.Position,
                phase2 ? 3 : 2
                );

                EnterRecover(enemy, phase2 ? 0.3f : 0.6f);
            }
        }
    }
}
