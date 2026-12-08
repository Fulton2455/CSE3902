using _3902sprint0.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    public partial class EnemyManager
    {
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
    }
}
