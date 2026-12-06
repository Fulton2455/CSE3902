using _3902sprint0.Environment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3902sprint0
{
    public class Fireball2 : Ientity, IProjectile
    {
        public bool IsFinished => finishedDetonation;
        public Texture2D Texture { get; private set; }
        private Vector2 position;
        private double detonationTimer = 0;
        private FireballSprite fireballSprite;

       

        private Vector2 direction;
        private Room room;
       
        private float speed = 600f;
        private bool isActive = false;

        private IEnemyTileInteraction tileInteraction;

        private float detonationTime = 1.5f;

        private bool isHostile = false;

        public bool finishedDetonation = false;
        private int detCount = 0;
        public bool IsActive => isActive;
        public bool IsHostile => isHostile;
        public int Damage { get; set; } = 1;
        public Rectangle Bounds => GetBoundsAt(position);

        
        public void Launch(Vector2 position, Vector2 direction, bool isHostile)
        {
            generateEntity(position, direction, isHostile);
        }  
private Rectangle GetBoundsAt(Vector2 pos) => new Rectangle((int)(pos.X + 64), (int)(pos.Y + 16), 3, 3);
        public Fireball2(Texture2D texture, FireballSprite fireballSprite, Room room
        )
        {
            Texture = texture;
            this.fireballSprite = fireballSprite;
            this.room = room;
            this.tileInteraction = new FlyingEnemyTileInteraction();
        }
        public void generateEntity(Vector2 position, Vector2 direction, bool isHostile)
        {
            SoundManager.PlayFireballShoot();


            this.position = position;
            this.direction = direction;
            this.direction.Normalize();
            isActive = true;
            detonationTimer = 0;
            fireballSprite.SetLocation(position);
            fireballSprite.SetDirection(this.direction);
            fireballSprite.activate();
            this.isHostile = isHostile;
            
        }

        public void Hit()
        {
        if (!isActive) return;
        fireballSprite.deactivate();
        isActive = false;
        }
        
        public void Update(GameTime gameTime)
        {
            if (detCount > 1) { finishedDetonation = true; }
            if (isActive)
            {
                move(gameTime);
                
                detonationTimer += gameTime.ElapsedGameTime.TotalSeconds;
                fireballSprite.SetLocation(position);


                if (detonationTimer >= detonationTime)
                {
                    fireballSprite.deactivate();
                    detCount++;

                    isActive = false;
                   
                }
          


            }
            fireballSprite.UpdateSprite(gameTime);
        }
        public void ApplyEffect(Vector2 position)
        {
            this.position = position;

        }
        public void Draw(SpriteBatch spriteBatch)
        {
            fireballSprite.Draw(spriteBatch);
        }
        public void Reset()
        {
            isActive = false;
            fireballSprite.deactivate();
        }
        private void move(GameTime gameTime)
        {
            float elapsedTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 attemptedPosition = position + direction * elapsedTime * speed;
            Rectangle bounds = GetBoundsAt(attemptedPosition);
            if (room.CanEnter(bounds, direction, null, tileInteraction))
            {
                position = attemptedPosition;

            }
            else
            {
                detonationTimer = 1.5f;
                speed = 0;
            }
        }
    }

}

