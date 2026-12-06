using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // An enemy's health, damage and behavior wiring. Movement lives in EnemyMotion,
    // drawing in EnemySprite, decisions in the AI.
    public class Enemy : IEnemy
    {
        private const float DamageCooldownSeconds = 0.8f;
        private static readonly Color DormantTint = new Color(110, 110, 120);

        private readonly EnemyDefinition definition;
        private readonly IEnemyAI ai;
        private readonly IEnemyTileInteraction tileInteraction;
        private readonly EnemySprite sprite;
        private readonly EnemyMotion motion;
        private readonly EnemyBuffs buffs = new EnemyBuffs();

        private int health;
        private float damageCooldown;
        private Direction currentDirection = Direction.Down;

        // ---- state other classes read ----
        public EnemyType Type => definition.Type;
        public Vector2 Position => motion.Position;
        public Vector2 Velocity => motion.Velocity;
        public int Health => health;
        public int MaxHealth => definition.Health;
        public int Damage => definition.Damage;
        public float MovementSpeed => definition.MovementSpeed;
        
        public IEnemyTileInteraction TileInteraction => tileInteraction;
       
        public Rectangle bounds => new Rectangle(
            (int)(Position.X - definition.Size), (int)(Position.Y - definition.Size),
            definition.Size * 2, definition.Size * 2);

       
        private bool IsDormant => ai is IAwakenable awakenable && awakenable.IsDormant;
        

        public bool IsDying => sprite.Current == EnemyAnimation.Death;
        public bool IsDead => IsDying && sprite.IsFinished;
        public bool IsAttacking => sprite.Current == EnemyAnimation.Attack;
        public bool CanDamagePlayer => damageCooldown <= 0f && !IsDying && !IsDormant && Damage > 0;

        private bool IsEnraged => definition.Type == EnemyType.ToadBoss && health <= MaxHealth / 2;
        private bool CanMove => !IsDying && !IsAttacking && !sprite.IsTimed;

        public Enemy(EnemyDefinition definition, IEnemyAI ai, IEnemyTileInteraction tileInteraction,
            EnemyPlacement placement)
        {
            this.definition = definition;
            this.ai = ai;
            this.tileInteraction = tileInteraction;

            health = definition.Health;
            sprite = new EnemySprite(definition.SpriteSheet, EnemySheetLayout.For(definition.Type));
            motion = new EnemyMotion(placement, definition.Size, tileInteraction);
        }

        // Temporary: lets EnemyManager keep compiling while it is moved to the constructor above.
        // Delete once nothing calls it.
        [Obsolete("Create an EnemyDefinition and EnemyPlacement instead; delete this after EnemyManager is migrated.")]
        public Enemy(EnemyType enemyType, IEnemyAI enemyAI, IEnemyTileInteraction tileInteraction,
            Texture2D spriteSheet, Vector2 position, int size, int health, int damage,
            float movementSpeed, float acceleration, Rectangle movementBounds, Room room)
            : this(
                new EnemyDefinition
                {
                    Type = enemyType, SpriteSheet = spriteSheet, Size = size, Health = health,
                    Damage = damage, MovementSpeed = movementSpeed, Acceleration = acceleration
                },
                enemyAI, tileInteraction, new EnemyPlacement(position, room, movementBounds))
        {
        }

        // ---------- per-frame ----------

        public void Update(GameTime gameTime, float terrainAcceleration)
        {
            sprite.Frozen = IsDormant && !IsDying;
            sprite.Update(gameTime);
            ReturnToIdleAfterAttack();
            buffs.Update(gameTime);

            Player player = Game1.currentPlayer;
            if (player == null || player.IsDead)
            {
                HoldStill();
                return;
            }

            if (!IsDying)
                ai.Update(this, player, gameTime, terrainAcceleration);

            UpdateDamageCooldown(gameTime);

            if (!IsDying)
                motion.KeepInsideBounds();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            sprite.Draw(spriteBatch, bounds, currentDirection, IsEnraged, Tint());
        }

        // ---------- movement (called by the AI) ----------

        public void Move(GameTime gameTime, float terrainAcceleration)
        {
            MoveInDirection(DirectionMath.ToVector(currentDirection), gameTime, terrainAcceleration);
        }

        public void MoveInDirection(Vector2 direction, GameTime gameTime, float terrainAcceleration)
        {
            if (!CanMove)
                return;

            float seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (direction != Vector2.Zero)
            {
                motion.Accelerate(direction, terrainAcceleration, MovementSpeed * buffs.SpeedMultiplier, seconds);
                SetDirectionFromVector(direction);
                sprite.Play(EnemyAnimation.Walk);
            }
            else
            {
                motion.SlowDown(terrainAcceleration, seconds);
                sprite.Play(EnemyAnimation.Idle);
            }

            IdleIfBlocked(motion.Advance(seconds));
        }

        public void LeapTowards(Vector2 target, GameTime gameTime, float leapSpeed)
        {
            float seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            IdleIfBlocked(motion.LeapTowards(target, leapSpeed, seconds));
        }

        public void StopMovement()
        {
            motion.Stop();
            if (sprite.Current == EnemyAnimation.Walk && !sprite.IsTimed)
                sprite.Play(EnemyAnimation.Idle);
        }

        public void SetDirection(Direction direction)
        {
            currentDirection = direction;
        }

        public void FaceTowards(Vector2 target)
        {
            Vector2 direction = target - Position;
            if (direction != Vector2.Zero)
                SetDirectionFromVector(direction);
        }

        // ---------- combat ----------

        public void StartDamageCoolDown()
        {
            damageCooldown = DamageCooldownSeconds;
        }

        public void StartAttack()
        {
            if (IsDying || sprite.IsTimed)
                return;

            Player player = Game1.currentPlayer;
            if (player != null)
                FaceTowards(player.Bounds.Center.ToVector2());

            sprite.Play(EnemyAnimation.Attack);
        }

        public void TakeDamage(int damageAmount)
        {
            if (IsDying || IsDormant)
                return;

            int remaining = buffs.AbsorbDamage(damageAmount);
            if (damageAmount > 0 && remaining <= 0)
                return;

            health -= remaining;
            sprite.FlashHit();
            SoundManager.PlayEnemyHit();

            if (health <= 0)
                BeginDeath();
        }

        public void Heal(int amount)
        {
            if (IsDying || amount <= 0)
                return;

            health = Math.Min(MaxHealth, health + amount);
        }

        public void Kill()
        {
            if (!IsDying)
                BeginDeath();
        }

        public void Awaken()
        {
            if (ai is IAwakenable awakenable)
                awakenable.Awaken();
        }

        // ---------- animation (called by boss AI) ----------

        public void PlayTimedAnimation(BossAnimation animation, float duration)
        {
            if (!IsDying)
                sprite.PlayFor(EnemyAnimations.FromBoss(animation), duration);
        }

        public void EndTimedAnimation()
        {
            if (!sprite.IsTimed)
                return;

            sprite.EndTimed();
            sprite.Play(EnemyAnimation.Idle);
        }

        // ---------- internals ----------

        private void BeginDeath()
        {
            health = 0;
            motion.Stop();
            sprite.EndTimed();
            sprite.Play(EnemyAnimation.Death);
        }

        // With nothing to chase (no player, or the player is dead) the enemy stands still.
        private void HoldStill()
        {
            motion.Stop();
            if (IsDying)
                return;

            sprite.EndTimed();
            sprite.Play(EnemyAnimation.Idle);
        }

        // A normal (untimed) attack clip ends by itself; the enemy goes back to idle.
        private void ReturnToIdleAfterAttack()
        {
            if (IsAttacking && !sprite.IsTimed && sprite.IsFinished)
                sprite.Play(EnemyAnimation.Idle);
        }

        private void IdleIfBlocked(bool cameToRest)
        {
            if (cameToRest && !sprite.IsTimed)
                sprite.Play(EnemyAnimation.Idle);
        }

        private void UpdateDamageCooldown(GameTime gameTime)
        {
            damageCooldown = Math.Max(0f, damageCooldown - (float)gameTime.ElapsedGameTime.TotalSeconds);
        }

        private void SetDirectionFromVector(Vector2 direction)
        {
            currentDirection = DirectionMath.FromVector(direction);
        }

        private Color Tint()
        {
            if (ai is IAwakenable awakenable && awakenable.IsDormant)
                return Color.Lerp(DormantTint, Color.White, awakenable.AwakenProgress);

            return buffs.GetTint();
        }
    }
}