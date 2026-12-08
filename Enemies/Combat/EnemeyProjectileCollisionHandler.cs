using System;

namespace _3902sprint0
{
    internal sealed class EnemyProjectileCollisionHandler
    {
        private readonly fireballManager fireballs;
        private readonly Func<BombManager> getBombManager;
        private readonly Func<BoomerangManager> getBoomerangManager;

        public EnemyProjectileCollisionHandler(
            fireballManager fireballs,
            Func<BombManager> getBombManager,
            Func<BoomerangManager> getBoomerangManager)
        {
            this.fireballs = fireballs;
            this.getBombManager = getBombManager;
            this.getBoomerangManager = getBoomerangManager;
        }

        public void CheckHits(Enemy enemy)
        {
            if (enemy.IsDying || enemy.IsDead)
                return;

            CheckFireballHits(enemy);
            CheckBombHits(enemy);
            CheckBoomerangHits(enemy);
        }

        private void CheckFireballHits(Enemy enemy)
        {
            if (enemy.IgnoresProjectiles)
                return;

            foreach (Fireball fireball in fireballs.Fireballs)
            {
                if (fireball.IsHostile)
                    continue;

                if (fireball.IsActive && fireball.Bounds.Intersects(enemy.bounds))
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

            foreach (Fireball2 fireball in fireballs.Fireballs2)
            {
                if (!fireball.IsActive || fireball.IsHostile)
                    continue;

                if (fireball.Bounds.Intersects(enemy.bounds))
                {
                    enemy.TakeDamage(fireball.Damage);
                    fireball.Hit();
                }
            }
        }

        private void CheckBombHits(Enemy enemy)
        {
            BombManager bombs = getBombManager();
            if (bombs == null)
                return;

            foreach (Bomb bomb in bombs.Bombs)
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

        private void CheckBoomerangHits(Enemy enemy)
        {
            if (enemy.IgnoresProjectiles)
                return;

            BoomerangManager boomerangs = getBoomerangManager();
            if (boomerangs == null)
                return;

            foreach (Boomerang boomerang in boomerangs.Boomerangs)
            {
                if (!boomerang.HasDamaged(enemy) && boomerang.Bounds.Intersects(enemy.bounds))
                {
                    boomerang.MarkDamage(enemy);
                    enemy.TakeDamage(boomerang.Damage);
                }
            }
        }
    }
}
