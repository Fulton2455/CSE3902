using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Owns every projectile in the current room. Adding a projectile type means adding a
    // ProjectileType value, one factory line below, and a class that implements IProjectile.
    public class fireballManager
    {
        private readonly List<IProjectile> projectiles = new List<IProjectile>();
        private readonly Dictionary<ProjectileType, Func<IProjectile>> factories;

        private readonly Texture2D fireballTexture;
        private readonly Texture2D detonateTexture;
        private Texture2D acidTexture;
        private Room room;

        public fireballManager(Texture2D fireballTexture, Texture2D detonateTexture)
        {
            this.fireballTexture = fireballTexture;
            this.detonateTexture = detonateTexture;

            factories = new Dictionary<ProjectileType, Func<IProjectile>>
            {
                [ProjectileType.Fireball] = BuildFireball,
                [ProjectileType.Fireball2] = () => BuildBasicProjectile(fireballTexture),
                [ProjectileType.Acid] = () => BuildBasicProjectile(RequireAcidTexture())
            };
        }

        public void SetRoom(Room room)
        {
            this.room = room;
        }

        public void SetAcidTexture(Texture2D texture)
        {
            acidTexture = texture;
        }

        public void Create(ProjectileType type, Vector2 position, Vector2 direction, bool isHostile)
        {
            IProjectile projectile = factories[type]();
            projectile.Launch(position, direction, isHostile);
            projectiles.Add(projectile);
        }

        public void Update(GameTime gameTime)
        {
            projectiles.RemoveAll(p => p.IsFinished);

            for (int i = 0; i < projectiles.Count; i++)
                projectiles[i].Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (IProjectile projectile in projectiles)
                projectile.Draw(spriteBatch);
        }

        public void Clear()
        {
            projectiles.Clear();
        }

        /// <summary>Every projectile of one kind, for collision checks.</summary>
        public IEnumerable<T> Of<T>() where T : IProjectile
        {
            return projectiles.OfType<T>();
        }

        // ---------- factories ----------

        private IProjectile BuildFireball()
        {
            var sprite = new FireballSprite();
            sprite.Initialize(fireballTexture);

            var detonation = new detonateSprite();
            detonation.Initialize(detonateTexture);

            return new Fireball(fireballTexture, sprite, detonation, room);
        }

        private IProjectile BuildBasicProjectile(Texture2D texture)
        {
            var sprite = new FireballSprite();
            sprite.Initialize(texture);
            return new Fireball2(texture, sprite, room);
        }

        private Texture2D RequireAcidTexture()
        {
            if (acidTexture == null)
                throw new InvalidOperationException("Acid texture has not been initialized.");

            return acidTexture;
        }

        // ---------- old API, kept so existing callers compile; migrate them, then delete ----------

        public IReadOnlyList<Fireball> Fireballs => Of<Fireball>().ToList();
        public IReadOnlyList<Fireball2> Fireballs2 => Of<Fireball2>().ToList();

        [Obsolete("Use Create(ProjectileType.Acid, position, direction, true).")]
        public void CreateAcidProjectile(Vector2 position, Vector2 direction)
        {
            Create(ProjectileType.Acid, position, direction, true);
        }

        [Obsolete("Use Create(ProjectileType, ...).")]
        public void createFireball(int fireballtype, Vector2 position, Vector2 direction, bool isHostile)
        {
            if (fireballtype == 1 || fireballtype == 2)
                Create((ProjectileType)fireballtype, position, direction, isHostile);
        }

        [Obsolete("Use Clear().")]
        public void clearFireballs()
        {
            Clear();
        }
    }
}