using _3902sprint0.Environment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    public class ChestManager
    {
        private Dictionary<string, List<Chest>> roomChests =
        new Dictionary<string, List<Chest>>();

        private string currentRoomId;
        private List<Chest> chests;
        public IReadOnlyList<Chest> Chests => chests;
        private Texture2D chestTexture;
        public const float MinimumSpawnDistance = 300f;
        private const int MaxSpawnAttempts = 500;
        private const int ChestWidth = 48;
        private const int ChestHeight = 32;

        private Rectangle movementBounds;
        private Inventory inventory;
        private ItemDatabase database;
        private Player player;
        private Room room;
        private ItemConfirmationWindow confirmationWindow;

        public ChestManager(
            Texture2D chestTexture,
            Inventory inventory,
            ItemDatabase database,
            Room room,
            Rectangle movementBounds)
        {
            chests = new List<Chest>();

            this.chestTexture = chestTexture;
            this.inventory = inventory;
            this.database = database;
            this.room = room;
            this.movementBounds = movementBounds;
        }

        public void SetPlayer(Player player)
        {
            this.player = player;
        }

        public void SetConfirmationWindow(ItemConfirmationWindow window)
        {
            this.confirmationWindow = window;
        }

        public void SetRoom(Room room)
        {
            this.room = room;
        }

        public void SetRoom(Room room, string roomId)
        {
            this.room = room;
            currentRoomId = roomId;

            if (roomChests.ContainsKey(roomId))
            {
                chests = roomChests[roomId];
            }
            else
            {
                chests = new List<Chest>();
                roomChests[roomId] = chests;
                CreateRandomChest();
            }
        }

        public void SetMovementBounds(Rectangle movementBounds)
        {
            this.movementBounds = movementBounds;
        }

        public void DeleteChest(Chest chest)
        {
            chests.Remove(chest);
        }

        public void CreateChest(Vector2 position)
        {
            Chest newChest = new Chest(
                position,
                inventory,
                database,
                player,
                this,
                confirmationWindow);

            newChest.InitializeSprite(chestTexture);

            chests.Add(newChest);
        }

        public void CreateRandomChest()
        {
            Vector2 spawnPosition = ChestCreator.GetSpawnBehavior(
                movementBounds,
                room,
                player,
                ChestWidth,
                ChestHeight);

            CreateChest(spawnPosition);
        }

        public void Update(GameTime gameTime)
        {
            foreach (Chest chest in chests.ToList())
            {
                chest.Update(gameTime);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Chest chest in chests)
            {
                chest.Draw(spriteBatch);
            }
        }
    }
}
