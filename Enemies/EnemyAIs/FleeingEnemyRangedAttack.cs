using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    
    internal sealed class FleeingEnemyRangedAttack
    {
        private readonly fireballManager fireballs;

        public FleeingEnemyRangedAttack(fireballManager fireballs)
        {
            this.fireballs = fireballs;
        }

        public void TryAttack(Player player, Enemy enemy)
        {
            if (fireballs == null || player == null || enemy == null)
                return;

            Vector2 direction = player.getPosition() - enemy.Position;
            if (direction == Vector2.Zero)
                return;

            direction.Normalize();
            Vector2 origin = new Vector2(enemy.Position.X - 40f, enemy.Position.Y);
            fireballs.Create(ProjectileType.Fireball2, origin, direction, true);
        }
    }
}
