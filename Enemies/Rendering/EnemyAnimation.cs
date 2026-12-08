// Connor Fulton
namespace _3902sprint0
{
    // The names of the animations on an enemy sprite sheet.
    internal enum EnemyAnimation
    {
        Idle, Walk, Attack, Death, Telegraph, Leap, Spit, Summon, Recover
    }

    internal static class EnemyAnimations
    {
        public static EnemyAnimation FromBoss(BossAnimation animation)
        {
            switch (animation)
            {
                case BossAnimation.Melee: return EnemyAnimation.Attack;
                case BossAnimation.Telegraph: return EnemyAnimation.Telegraph;
                case BossAnimation.Leap: return EnemyAnimation.Leap;
                case BossAnimation.Spit: return EnemyAnimation.Spit;
                case BossAnimation.Summon: return EnemyAnimation.Summon;
                default: return EnemyAnimation.Recover;
            }
        }
    }
}