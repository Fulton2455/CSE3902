using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Builds enemies: looks up their stats, picks their AI and art, and finds somewhere to spawn them.
    public static class EnemyCreator
    {
        public const float MinimumSpawnDistance = 300f;
        private const int MaxSpawnAttempts = 500;

        private readonly record struct EnemyStats(int Health, int Damage, float MovementSpeed, int Size);

        private static readonly EnemyStats Fallback = new EnemyStats(1, 1, 100f, 64);

        private static readonly Dictionary<EnemyType, EnemyStats> Stats = new Dictionary<EnemyType, EnemyStats>
        {
            [EnemyType.Basic] = new EnemyStats(2, 1, 100f, 64),
            [EnemyType.Chaser] = new EnemyStats(1, 2, 150f, 48),
            [EnemyType.Fleeing] = new EnemyStats(1, 3, 190f, 80),
            [EnemyType.Erratic] = new EnemyStats(3, 3, 125f, 32),
            [EnemyType.ToadBoss] = new EnemyStats(12, 3, 100f, 128),
            [EnemyType.BossMinion] = new EnemyStats(1, 1, 120f, 48),
            [EnemyType.StoneBoss] = new EnemyStats(20, 0, 155f, 96),
            [EnemyType.StoneStatue] = new EnemyStats(4, 2, 135f, 48)
        };

        public static Enemy CreateEnemy(
            EnemyType enemyType,
            Texture2D toadTexture,
            Texture2D slimeTexture,
            Texture2D zombieTexture,
            Texture2D mageTexture,
            Texture2D batTexture,
            Rectangle movementBounds,
            Room room,
            Player player,
            fireballManager fireballManager,
            EnemyManager enemyManager = null,
            Vector2? requestedSpawnPosition = null,
            Texture2D stoneBossTexture = null,
            Texture2D statueTexture = null)
        {
            EnemyStats stats = GetStats(enemyType);
            EnemyTextures textures = CreateTextures(
                toadTexture, slimeTexture, zombieTexture, mageTexture, batTexture,
                stoneBossTexture, statueTexture);

            Vector2 spawnPosition = requestedSpawnPosition
                ?? FindSpawnPosition(movementBounds, room, player, stats.Size);

            return new Enemy(
                CreateDefinition(enemyType, stats, textures),
                CreateAI(enemyType, enemyManager, fireballManager, player),
                CreateTileInteraction(enemyType),
                new EnemyPlacement(spawnPosition, room, movementBounds));
        }

        private static EnemyStats GetStats(EnemyType enemyType)
        {
            return Stats.TryGetValue(enemyType, out EnemyStats stats) ? stats : Fallback;
        }

        private static EnemyTextures CreateTextures(
            Texture2D toad, Texture2D slime, Texture2D zombie, Texture2D mage,
            Texture2D bat, Texture2D stoneBoss, Texture2D statue)
        {
            return new EnemyTextures
            {
                Toad = toad,
                Slime = slime,
                Zombie = zombie,
                Mage = mage,
                Bat = bat,
                StoneBoss = stoneBoss,
                Statue = statue
            };
        }

        private static EnemyDefinition CreateDefinition(
            EnemyType type, EnemyStats stats, EnemyTextures textures)
        {
            return new EnemyDefinition
            {
                Type = type,
                SpriteSheet = textures.For(type),
                Size = stats.Size,
                Health = stats.Health,
                Damage = stats.Damage,
                MovementSpeed = stats.MovementSpeed
            };
        }

        private static IEnemyAI CreateAI(EnemyType type, EnemyManager enemyManager,
            fireballManager fireballs, Player player)
        {
            switch (type)
            {
                case EnemyType.Chaser:
                case EnemyType.BossMinion:
                    return new ChaserEnemyAI();
                case EnemyType.Fleeing:
                    return new FleeingEnemyAI(fireballs);
                case EnemyType.Erratic:
                    return new ErraticEnemyAI();
                case EnemyType.ToadBoss:
                    return new BossEnemyAI(enemyManager, fireballs);
                case EnemyType.StoneBoss:
                    return new StoneBossAI(enemyManager, fireballs, player?.inventory?.Items);
                case EnemyType.StoneStatue:
                    return new StatueEnemyAI();
                default:
                    return new BasicEnemyAI();
            }
        }

        private static IEnemyTileInteraction CreateTileInteraction(EnemyType type)
        {
            if (type == EnemyType.Erratic)
                return new FlyingEnemyTileInteraction();

            return new GroundEnemyTileInteraction();
        }

        // ---------- spawn position ----------

        // Prefers a free spot away from the player; settles for any free spot; else the room's center.
        private static Vector2 FindSpawnPosition(Rectangle movementBounds, Room room, Player player, int size)
        {
            Vector2? playerCenter = player?.Bounds.Center.ToVector2();

            for (int attempt = 0; attempt < MaxSpawnAttempts; attempt++)
            {
                Vector2 candidate = RandomPointInside(movementBounds, size);

                bool tooClose = playerCenter.HasValue
                    && Vector2.Distance(candidate, playerCenter.Value) < MinimumSpawnDistance;

                if (!tooClose && IsFree(room, candidate, size))
                    return candidate;
            }

            for (int attempt = 0; attempt < MaxSpawnAttempts; attempt++)
            {
                Vector2 candidate = RandomPointInside(movementBounds, size);
                if (IsFree(room, candidate, size))
                    return candidate;
            }

            return movementBounds.Center.ToVector2();
        }

        private static Vector2 RandomPointInside(Rectangle bounds, int size)
        {
            float half = size / 2f;
            float x = bounds.Left + half + Random.Shared.NextSingle() * (bounds.Width - size);
            float y = bounds.Top + half + Random.Shared.NextSingle() * (bounds.Height - size);
            return new Vector2(x, y);
        }

        private static bool IsFree(Room room, Vector2 center, int size)
        {
            if (room == null)
                return true;

            var area = new Rectangle((int)(center.X - size / 2f), (int)(center.Y - size / 2f), size, size);

            foreach (ITile tile in room.Tiles)
            {
                if (tile.Bounds.Intersects(area))
                    return false;
            }

            return true;
        }
    }
}