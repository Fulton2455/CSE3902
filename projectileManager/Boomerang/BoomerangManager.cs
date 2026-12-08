using System.Collections.Generic;
using _3902sprint0.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    public class Boomerang
    {
        private const int HitboxSize = 32;
        private readonly HashSet<Enemy> damagedEnemies = new HashSet<Enemy>();

        public BoomerangMovement Movement { get; }
        public BoomerangSprite Sprite { get; }
        public int Damage { get; set; } = 2;
        public Rectangle Bounds => GetBoundsAt(Movement.Position);

        public Boomerang(BoomerangMovement movement, BoomerangSprite sprite)
        {
            Movement = movement;
            Sprite = sprite;
        }

        public bool HasDamaged(Enemy enemy) => damagedEnemies.Contains(enemy);
        public void MarkDamage(Enemy enemy) => damagedEnemies.Add(enemy);
        public void ClearDamaged() => damagedEnemies.Clear();

        public static Rectangle GetBoundsAt(Vector2 center) => new Rectangle(
            (int)center.X - HitboxSize / 2,
            (int)center.Y - HitboxSize / 2,
            HitboxSize,
            HitboxSize
        );
    }

    public class BoomerangManager
    {
        private const int MaxActive = 1;
        private const float MaxPlayerSpeed = 1000f;

        private readonly List<Boomerang> boomerangs = new List<Boomerang>();
        private readonly Texture2D texture;
        private readonly IEnemyTileInteraction tileInteraction = new FlyingEnemyTileInteraction();
        private Room room;

        private Vector2? lastPlayerCenter;
        private Vector2 playerVelocity;

        public IReadOnlyList<Boomerang> Boomerangs => boomerangs;
        public bool CanThrow => boomerangs.Count < MaxActive;

        public BoomerangManager(Texture2D texture)
        {
            this.texture = texture;
        }

        public void SetRoom(Room room)
        {
            this.room = room;
            Clear();
        }

        public void Throw(Vector2 start, Vector2 aimDirection)
        {
            if (!CanThrow) return;

            BoomerangSprite sprite = new BoomerangSprite();
            sprite.Initialize(texture);
            sprite.SetLocation(start);
            sprite.activate();

            boomerangs.Add(new Boomerang(
                new BoomerangMovement(start, aimDirection, playerVelocity),
                sprite));

            SoundManager.PlayFireballShoot(); // swap for a boomerang sound
        }

        public void Update(GameTime gameTime, Vector2 playerCenter)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (dt <= 0f) return;

            TrackPlayer(dt, playerCenter);

            for (int i = boomerangs.Count - 1; i >= 0; i--)
            {
                Boomerang b = boomerangs[i];
                bool wasReturning = b.Movement.IsReturning;
                Vector2 previous = b.Movement.Position;

                b.Movement.Update(dt, playerCenter);
                CheckWall(b, previous);

                if (!wasReturning && b.Movement.IsReturning) b.ClearDamaged();

                if (b.Movement.IsCaught || b.Movement.IsExpired)
                {
                    boomerangs.RemoveAt(i);
                    continue;
                }

                b.Sprite.SetLocation(b.Movement.Position);
                b.Sprite.UpdateSprite(gameTime);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Boomerang b in boomerangs)
            {
                b.Sprite.Draw(spriteBatch);
            }
        }

        public void Clear()
        {
            boomerangs.Clear();
            lastPlayerCenter = null;
            playerVelocity = Vector2.Zero;
        }

        private void TrackPlayer(float dt, Vector2 playerCenter)
        {
            playerVelocity = lastPlayerCenter.HasValue
                ? (playerCenter - lastPlayerCenter.Value) / dt
                : Vector2.Zero;

            if (playerVelocity.Length() > MaxPlayerSpeed) playerVelocity = Vector2.Zero;

            lastPlayerCenter = playerCenter;
        }

        private void CheckWall(Boomerang b, Vector2 previous)
        {
            if (room == null) return;

            Vector2 current = b.Movement.Position;
            Vector2 step = current - previous;
            if (step == Vector2.Zero) return;

            Vector2 direction = Vector2.Normalize(step);
            if (CanFly(current, direction)) return;

            if (!CanFly(previous, direction)) return;

            bool blockedX = !CanFly(new Vector2(current.X, previous.Y), direction);
            bool blockedY = !CanFly(new Vector2(previous.X, current.Y), direction);

            if (!blockedX && !blockedY) blockedX = blockedY = true;

            b.Movement.HitWall(previous, blockedX, blockedY);
        }

        private bool CanFly(Vector2 center, Vector2 direction) =>
            room.CanEnter(Boomerang.GetBoundsAt(center), direction, null, tileInteraction);
    }
}
