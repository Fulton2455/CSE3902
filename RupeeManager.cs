using System.Collections.Generic;
using _3902sprint0.Environment;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    internal class RupeeManager
    {
        private const int RupeeSize = 48;

        private readonly Dictionary<string, Rupee> roomRupees = new Dictionary<string, Rupee>();
        private readonly Texture2D texture;
        private readonly Rectangle movementBounds;

        private Rupee current;
        private Player player;

        public RupeeManager(Texture2D texture, Rectangle movementBounds)
        {
            this.texture = texture;
            this.movementBounds = movementBounds;
        }

        public void SetPlayer(Player player)
        {
            this.player = player;
        }

        public void SetRoom(Room room, string roomId)
        {
            if (!roomRupees.TryGetValue(roomId, out current))
            {
                current = new Rupee(Vector2.Zero, texture);
                roomRupees[roomId] = current;
            }

            Vector2 center = ChestCreator.GetSpawnBehavior(
                movementBounds, room, player, RupeeSize, RupeeSize);

            current.Reset(center - new Vector2(RupeeSize / 2f, RupeeSize / 2f));
        }

        public void Update(GameTime gameTime)
        {
            current?.Update(gameTime, player);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            current?.Draw(spriteBatch);
        }
    }
}