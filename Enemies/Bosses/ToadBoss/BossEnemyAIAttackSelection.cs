using Microsoft.Xna.Framework;
using System;

namespace _3902sprint0
{
    public partial class BossEnemyAI
    {
        private void updateApproach(
            Enemy enemy,
            Player player,
            GameTime gameTime, float acceleration)
        {
            Vector2 toPlayer = player.Location - enemy.Position;

            float distance = toPlayer.Length();

            if (distance > 90f)
            {
                enemy.MoveInDirection(
                toPlayer,
                gameTime,
                acceleration
                );
            }
            else
            {
                enemy.StopMovement();
            }

            if (stateTimer > 0f)
            {
                return;
            }

            if (summonCooldown <= 0f &&
            enemyManager.CanSpawnBossMinion())
            {
                state = BossState.Summon;
                stateTimer = 0.75f;
                summonCooldown = phase2 ? 7f : 12f;
                enemy.StopMovement();
                enemy.FaceTowards(player.Location);
                enemy.PlayTimedAnimation(BossAnimation.Summon, stateTimer);
                return;
            }

            if (attackCooldown > 0f)
            {
                return;
            }


            ChooseAttack(enemy, player, distance);
        }

        private void ChooseAttack(Enemy enemy, Player player, float distance)
        {
            float roll = (float)random.NextDouble();

            if (ShouldUseMelee(distance, roll))
                BeginMelee(enemy, player);
            else if (ShouldLeap(roll))
                BeginLeapTelegraph(enemy, player);
            else
                BeginAcidSpit(enemy, player);

            enemy.StopMovement();
            attackCooldown = phase2 ? 0.8f : 1.5f;
        }

        private bool ShouldUseMelee(float distance, float roll)
        {
            return distance <= 120f && roll < 0.4f;
        }

        private bool ShouldLeap(float roll)
        {
            return roll < (phase2 ? 0.55f : 0.35f);
        }

        private void BeginMelee(Enemy enemy, Player player)
        {
            state = BossState.Melee;
            stateTimer = 0.45f;
            BeginTelegraphedAction(enemy, player.Location, BossAnimation.Melee);
        }

        private void BeginLeapTelegraph(Enemy enemy, Player player)
        {
            leapTarget = player.Location;
            state = BossState.TelegraphLeap;
            stateTimer = phase2 ? 0.55f : 0.8f;
            BeginTelegraphedAction(enemy, leapTarget, BossAnimation.Telegraph);
        }

        private void BeginAcidSpit(Enemy enemy, Player player)
        {
            state = BossState.AcidSpit;
            stateTimer = 0.5f;
            BeginTelegraphedAction(enemy, player.Location, BossAnimation.Spit);
        }

        private void BeginTelegraphedAction(Enemy enemy, Vector2 target, BossAnimation animation)
        {
            enemy.StopMovement();
            enemy.FaceTowards(target);
            enemy.PlayTimedAnimation(animation, stateTimer);
        }
    }
}
