using _3902sprint0.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    public partial class EnemyManager
    {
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

                projectileCollisionHandler.CheckHits(enemy);
            }

            
            hazardManager.Update(gameTime);
            ShatterStatuesIfBossFell();
        }

        public void draw(SpriteBatch spriteBatch)
        {
            foreach (Enemy enemy in enemies)
            {
                enemy.Draw(spriteBatch);
            }
            hazardManager.Draw(spriteBatch);
        }
    }
}
