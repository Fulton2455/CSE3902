using _3902sprint0.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    public class EnemyManager
    {
        private readonly List<Enemy> enemies;
        public IReadOnlyList<Enemy> Enemies => enemies;
        private readonly List<BossShockwave> bossShockwaves = new List<BossShockwave>();
        private readonly List<StoneBossArenaStrike> stoneBossArenaStrikes = new List<StoneBossArenaStrike>();
        private Texture2D ShockwavePixel;
        private Texture2D toadTexture;

        private fireballManager fireballManager;

        private readonly Texture2D slimeTexture;
        private readonly Texture2D zombieTexture;
        private readonly Texture2D mageTexture;
        private readonly Texture2D batTexture;
        private Texture2D stoneBossTexture;
        private Texture2D statueTexture;
        private BombManager bombManager;
        private BoomerangManager boomerangManager;

        private readonly Player player;

        private Room room;

        private Rectangle movementBounds;

        private static readonly System.Random random = new System.Random();

        public EnemyManager(
            Player player,

            Texture2D slimeTexture,
            Texture2D zombieTexture,
            Texture2D mageTexture,
            Texture2D batTexture,
            Texture2D toadTexture,
            Texture2D shockwavePixel,
            fireballManager fireballManager)
        {
            this.player = player;
            this.slimeTexture = slimeTexture;
            this.zombieTexture = zombieTexture;
            this.mageTexture = mageTexture;
            this.batTexture = batTexture;
            this.toadTexture = toadTexture;
            this.ShockwavePixel = shockwavePixel;
            this.fireballManager = fireballManager;

            enemies = new List<Enemy>();
        }
        // Optional: dedicated sheets for the stone boss and statues. Until these are set the boss borrows the
        // toad sheet and the statues borrow the zombie sheet.
        public void SetStoneTextures(Texture2D stoneBossTexture, Texture2D statueTexture)
        {
            this.stoneBossTexture = stoneBossTexture;
            this.statueTexture = statueTexture;
        }
        public void SetBombManager(BombManager bombManager)
        {
            this.bombManager = bombManager;
        }
        public void SetBoomerangManager(BoomerangManager boomerangManager)
        {
            this.boomerangManager = boomerangManager;
        }
        public void SetMovementBounds(Rectangle movementBounds)
        {
            this.movementBounds = movementBounds;
        }
        public void SetRoom(Room room)
        {
            this.room = room;
        }

        public void CreateBossShockwave(
            Vector2 position,
            float radius,
            float duration,
            int damage)
        {
            bossShockwaves.Add(
                new BossShockwave(position, radius, duration, damage, ShockwavePixel));
        }
        public void CreateStoneBossArenaAttack(Vector2 target)
        {
            // A three-point rockfall pattern pressures the player without covering the entire arena.
            Vector2[] offsets =
            {
                Vector2.Zero,
                new Vector2(-145f, 90f),
                new Vector2(145f, -90f)
            };
            foreach (Vector2 offset in offsets)
            {
                Vector2 position = target + offset;
                position.X = MathHelper.Clamp(position.X, movementBounds.Left + 80f, movementBounds.Right - 80f);
                position.Y = MathHelper.Clamp(position.Y, movementBounds.Top + 80f, movementBounds.Bottom - 80f);
                stoneBossArenaStrikes.Add(new StoneBossArenaStrike(position, ShockwavePixel));
            }
        }

        private void UpdateStoneBossArenaStrikes(GameTime gameTime)
        {
            foreach (StoneBossArenaStrike strike in stoneBossArenaStrikes)
                strike.Update(gameTime, player);
            stoneBossArenaStrikes.RemoveAll(strike => strike.IsFinished);
        }

        private void UpdateBossShockwave(GameTime gameTime)
        {
            foreach (BossShockwave shockwave in bossShockwaves)
            {
                shockwave.Update(gameTime, player);
            }
            bossShockwaves.RemoveAll(shockwave => shockwave.IsFinished);
        }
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


                if (candidateBounds.Left < movementBounds.Left ||
                candidateBounds.Right > movementBounds.Right ||
                candidateBounds.Top < movementBounds.Top ||
                candidateBounds.Bottom > movementBounds.Bottom)
                {
                    continue;
                }


                if (room == null || room.IsBlocked(candidateBounds))
                {
                    continue;
                }


                if (candidateBounds.Intersects(player.Bounds))
                {
                    continue;
                }


                bool overlapsEnemy = false;

                foreach (Enemy enemy in enemies)
                {
                    if (enemy.IsDead)
                    {
                        continue;
                    }

                    if (candidateBounds.Intersects(enemy.bounds))
                    {
                        overlapsEnemy = true;
                        break;
                    }
                }

                if (overlapsEnemy)
                {
                    continue;
                }

                spawnPosition = candidate;
                return true;
            }


            spawnPosition = Vector2.Zero;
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
        public void RespawnEnemies(params EnemyType[] enemyTypes)
        {
            enemies.Clear();
            int statueIndex = 0;
            foreach (EnemyType enemyType in enemyTypes)
            {
                Vector2? requestedPosition = null;
                if (enemyType == EnemyType.StoneStatue)
                {
                    requestedPosition = GetStatuePosition(statueIndex);
                    statueIndex++;
                }

                Enemy enemy = EnemyCreator.CreateEnemy(enemyType,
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
                    requestedPosition,
                    stoneBossTexture,
                    statueTexture);
                enemies.Add(enemy);
            }
        }

        // The four statues stand in a rectangle around the room (fractions of the room bounds).
        private static readonly Vector2[] StatueSlots =
        {
            new Vector2(0.2f, 0.25f),
            new Vector2(0.8f, 0.25f),
            new Vector2(0.2f, 0.75f),
            new Vector2(0.8f, 0.75f)
        };
        private const int StatueSize = 48;

        // Returns null if the slot is blocked, in which case the creator falls back to a random free spot.
        private Vector2? GetStatuePosition(int index)
        {
            if (index < 0 || index >= StatueSlots.Length)
                return null;

            Vector2 slot = StatueSlots[index];
            Vector2 position = new Vector2(
                movementBounds.Left + movementBounds.Width * slot.X,
                movementBounds.Top + movementBounds.Height * slot.Y);

            Rectangle statueBounds = new Rectangle(
                (int)(position.X - StatueSize / 2f),
                (int)(position.Y - StatueSize / 2f),
                StatueSize,
                StatueSize);

            if (room != null && room.IsBlocked(statueBounds))
                return null;

            return position;
        }

        private static bool IsSleepingStatue(Enemy enemy)
        {
            return enemy.Type == EnemyType.StoneStatue
                && enemy.IsDormant
                && !enemy.IsAwakening
                && !enemy.IsDying
                && !enemy.IsDead;
        }

        public int SleepingStatueCount()
        {
            int count = 0;
            foreach (Enemy enemy in enemies)
            {
                if (IsSleepingStatue(enemy))
                    count++;
            }
            return count;
        }

        public int AwakeStatueCount()
        {
            int count = 0;
            foreach (Enemy enemy in enemies)
            {
                if (enemy.Type == EnemyType.StoneStatue && !enemy.IsDormant && !enemy.IsDying && !enemy.IsDead)
                    count++;
            }
            return count;
        }

        // Wakes the sleeping statue closest to the target (the boss passes the player's position).
        public bool AwakenStatueNearest(Vector2 target)
        {
            Enemy nearest = null;
            float nearestDistance = float.MaxValue;

            foreach (Enemy enemy in enemies)
            {
                if (!IsSleepingStatue(enemy))
                    continue;

                float distance = Vector2.Distance(enemy.Position, target);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy;
                }
            }

            if (nearest == null)
                return false;

            nearest.Awaken();
            return true;
        }

        // When the stone boss falls, whatever statues are left crumble with it.
        private void ShatterStatuesIfBossFell()
        {
            bool bossFell = false;
            foreach (Enemy enemy in enemies)
            {
                if (enemy.Type == EnemyType.StoneBoss && (enemy.IsDying || enemy.IsDead))
                {
                    bossFell = true;
                    break;
                }
            }

            if (!bossFell)
                return;

            foreach (Enemy enemy in enemies)
            {
                if (enemy.Type == EnemyType.StoneStatue)
                    enemy.Kill();
            }
        }
        public void update(GameTime gameTime, float terrainAcceleration)
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = enemies[i];
                enemy.Update(gameTime, terrainAcceleration);

                if (enemy.IsDead)
                {
                    enemies.RemoveAt(i);
                    Achievements.Slayer(1);
                    if (enemy.
                        Type == EnemyType.ToadBoss)
                    {
                        Achievements.ToadKilled();
                    }
                    continue;
                }

                if (enemy.bounds.Intersects(player.Bounds) && enemy.CanDamagePlayer)
                {
                    enemy.StartAttack();
                    player.TakeDamage(enemy.Damage, enemy.Position);
                    enemy.StartDamageCoolDown();
                }

                CheckFireballHits(enemy);
                CheckBombHits(enemy);
                CheckBoomerangHits(enemy);
            }

            // Update boss arena hazards and shockwaves once per frame, not once per enemy.
            UpdateBossShockwave(gameTime);
            UpdateStoneBossArenaStrikes(gameTime);
            ShatterStatuesIfBossFell();
        }


        private void CheckFireballHits(Enemy enemy)
        {
            if (enemy.IsDying || enemy.IsDead || enemy.IgnoresProjectiles)
                return;

            foreach (Fireball fireball in fireballManager.Fireballs)
            {
                if (fireball.IsHostile)
                    continue;

                if (fireball.IsActive &&
                    fireball.Bounds.Intersects(enemy.bounds))
                {
                    enemy.TakeDamage(fireball.Damage);
                    fireball.Hit();
                }

                if (fireball.IsExplosionActive &&
                    !fireball.HasExplosionDamaged(enemy) &&
                    fireball.ExplosionBounds.Intersects(enemy.bounds))
                {
                    fireball.MarkExplosionDamage(enemy);
                    enemy.TakeDamage(fireball.ExplosionDamage);
                }
            }

            foreach (Fireball2 fireball2 in fireballManager.Fireballs2)
            {
                if (!fireball2.IsActive || fireball2.IsHostile)
                    continue;

                if (fireball2.Bounds.Intersects(enemy.bounds))
                {
                    enemy.TakeDamage(fireball2.Damage);
                    fireball2.Hit();
                }
            }
        }

        private void CheckBoomerangHits(Enemy enemy)
        {
            if (boomerangManager == null || enemy.IsDying || enemy.IsDead || enemy.IgnoresProjectiles)
                return;

            foreach (Boomerang boomerang in boomerangManager.Boomerangs)
            {
                if (!boomerang.HasDamaged(enemy) &&
                    boomerang.Bounds.Intersects(enemy.bounds))
                {
                    boomerang.MarkDamage(enemy);
                    enemy.TakeDamage(boomerang.Damage);
                }
            }
        }

        public void draw(SpriteBatch spriteBatch)
        {
            foreach (Enemy enemy in enemies)
            {
                enemy.Draw(spriteBatch);
            }
            foreach (BossShockwave shockwave in bossShockwaves)
            {
                shockwave.draw(spriteBatch);
            }
            foreach (StoneBossArenaStrike strike in stoneBossArenaStrikes)
            {
                strike.Draw(spriteBatch);
            }
        }

        private void CheckBombHits(Enemy enemy)
        {
            if (bombManager == null || enemy.IsDying || enemy.IsDead)
                return;

            foreach (Bomb bomb in bombManager.Bombs)
            {
                if (bomb.IsExplosionActive &&
                    !bomb.HasExplosionDamaged(enemy) &&
                    bomb.ExplosionBounds.Intersects(enemy.bounds))
                {
                    bomb.MarkExplosionDamage(enemy);
                    enemy.TakeDamage(bomb.ExplosionDamage);
                }
            }
        }
    }

}
