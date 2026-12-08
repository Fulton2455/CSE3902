using Microsoft.Xna.Framework;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // State: stats, timers and read-only queries.
    public partial class Player
    {
        public const int Width = 128;
        public const int Height = 128;
        public const int MaxMana = 100;
        public const float ManaRegenerationRate = 4f;

        private const int StartingRupees = 1;
        private const float DefaultSpeed = 200f;
        private const float DefaultDamage = 1f;
        private const int DefaultShieldHealth = 6;
        private const float DefaultAcceleration = 500f;
        private const int DefaultMaxHealth = 12;

        public int RupeeCount { get; set; } = StartingRupees;
        public int BombCount { get; set; } = 0;
        public int mana = MaxMana;
        internal float manaRegenerationTimer = 0f;

        public Vector2 Location;
        public Vector2 Velocity;
        public Vector2 AimDirection;
        public Facing Facing { get; private set; } = Facing.Down;
        public float Speed = DefaultSpeed;
        public float Acceleration = DefaultAcceleration;
        public float damage = DefaultDamage;

        public readonly int playerMaxHealth = DefaultMaxHealth;
        public int Health { get; internal set; }
        public int MaxShieldHealth = DefaultShieldHealth;
        public int ShieldHealth { get; internal set; } = 0;

        internal bool invulnerable = false;
        internal double invulnerableTimer = 0;
        internal bool invisible = false;
        internal double invisibleTimer = 0;

        public bool HasCompass => inventory.HaveCompass;
        public bool HasMap => inventory.HaveMap;
        public bool IsInvisivble => invisible;
        public bool IsDead => Health <= 0;
        public bool HasFinishedDying => IsDying && PlayerSprite1.IsAnimationFinished();
        public bool IsAttacking => PlayerSprite1.IsAnimation(PlayerSprite.AnimationState.Attack);
        public bool IsCelebrating => PlayerSprite1.IsAnimation(PlayerSprite.AnimationState.Pickup);

        private bool IsDying => PlayerSprite1.IsAnimation(PlayerSprite.AnimationState.Death);
        private bool IsHurt => PlayerSprite1.IsAnimation(PlayerSprite.AnimationState.Hurt);
        private bool IsBusy => IsAttacking || PlayerSprite1.IsAnimation(PlayerSprite.AnimationState.UseItem);

        public Rectangle Bounds => GetBoundsAt(Location);
        public Rectangle SwordBounds => PlayerGeometry.SwordBounds(Bounds, Facing);

        internal Rectangle GetBoundsAt(Vector2 location)
        {
            return PlayerGeometry.BodyBounds(location, Width, Height);
        }

        public Vector2 getPosition()
        {
            return new Vector2(Location.X + Width / 2, Location.Y + Height / 2);
        }
    }
}
