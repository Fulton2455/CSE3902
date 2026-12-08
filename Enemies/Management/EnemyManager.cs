using _3902sprint0.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    public partial class EnemyManager
    {
        private readonly List<Enemy> enemies;
        public IReadOnlyList<Enemy> Enemies => enemies;
        private readonly EnemyHazardManager hazardManager;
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
        private readonly EnemyProjectileCollisionHandler projectileCollisionHandler;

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
            hazardManager = new EnemyHazardManager(shockwavePixel, player);
            this.fireballManager = fireballManager;

            enemies = new List<Enemy>();
            projectileCollisionHandler = new EnemyProjectileCollisionHandler(
                fireballManager, () => bombManager, () => boomerangManager);
        }
        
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
            hazardManager.SetMovementBounds(movementBounds);
        }
        public void SetRoom(Room room)
        {
            this.room = room;
        }

        public void CreateBossShockwave(Vector2 position, float radius, float duration, int damage)
        {
            hazardManager.CreateShockwave(position, radius, duration, damage);
        }

        public void CreateStoneBossArenaAttack(Vector2 target)
        {
            hazardManager.CreateStoneArenaAttack(target);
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

      
    }

}
