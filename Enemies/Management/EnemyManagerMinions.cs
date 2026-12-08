using _3902sprint0.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    public partial class EnemyManager
    {
        public bool CanSpawnBossMinion()
        {
            int minionCount = 0;
            foreach (Enemy enemy in enemies)
            {
                if (enemy.Type == EnemyType.BossMinion && !enemy.IsDead)
                {
                    minionCount++;
                }

            }
            return minionCount < 4;
        }

        private bool TryGetMinionSpawnPosition(
Vector2 bossPosition,
int minionSize,
out Vector2 spawnPosition)
        {
            const int attempts = 30;
            const float minimumDistanceFromBoss = 80f;

            for (int i = 0; i < attempts; i++)
            {

                float angle =
                (float)(random.NextDouble() * MathHelper.TwoPi);

                float distance =
                minimumDistanceFromBoss +
                (float)(random.NextDouble() * 80f);

                Vector2 candidate = bossPosition + new Vector2(
                (float)Math.Cos(angle) * distance,
                (float)Math.Sin(angle) * distance
                );

                Rectangle candidateBounds = new Rectangle(
                (int)(candidate.X - minionSize / 2f),
                (int)(candidate.Y - minionSize / 2f),
                minionSize,
                minionSize
                );


                if (!IsValidMinionSpawnPosition(candidateBounds))
                    continue;

                spawnPosition = candidate;
                return true;
            }


            spawnPosition = Vector2.Zero;
            return false;
        }

        private bool IsValidMinionSpawnPosition(Rectangle candidateBounds)
        {
            if (IsOutsideMovementBounds(candidateBounds))
                return false;

            if (room == null || room.IsBlocked(candidateBounds))
                return false;

            if (candidateBounds.Intersects(player.Bounds))
                return false;

            return !OverlapsLivingEnemy(candidateBounds);
        }

        private bool IsOutsideMovementBounds(Rectangle bounds)
        {
            return bounds.Left < movementBounds.Left
                || bounds.Right > movementBounds.Right
                || bounds.Top < movementBounds.Top
                || bounds.Bottom > movementBounds.Bottom;
        }

        private bool OverlapsLivingEnemy(Rectangle candidateBounds)
        {
            foreach (Enemy enemy in enemies)
            {
                if (!enemy.IsDead && candidateBounds.Intersects(enemy.bounds))
                    return true;
            }

            return false;
        }

        public void SpawnBossMinions(
            Vector2 bossPosition,
            int requestedCount)
        {
            const int minionSize = 48;

            for (int i = 0; i < requestedCount; i++)
            {
                if (!CanSpawnBossMinion())
                {
                    break;
                }

                if (!TryGetMinionSpawnPosition(
                bossPosition,
                minionSize,
                out Vector2 spawnPosition))
                {
                    continue;
                }
                Enemy minion = EnemyCreator.CreateEnemy(
                EnemyType.BossMinion,
                toadTexture,
                slimeTexture,
                zombieTexture,
                mageTexture,
                batTexture,
                movementBounds,
                room,
                player,
                fireballManager,
                this,
                spawnPosition);

                enemies.Add(minion);
            }
        }
    }
}
