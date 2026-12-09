
using _3902sprint0.Environment;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Manages chest creation, room storage, and interaction.
    public class ChestManager
    {
        public const float MinimumSpawnDistance = 300f;

        private const int ChestWidth = 48;
        private const int ChestHeight = 32;

        // Store chests separately for each room to preserve their state.
        private readonly Dictionary<string, List<Chest>> roomChests =
            new Dictionary<string, List<Chest>>();

        private List<Chest> chests;

        public IReadOnlyList<Chest> Chests => chests;

        private readonly Texture2D chestTexture;
        private readonly Inventory inventory;
        private readonly ItemDatabase database;

        private Rectangle movementBounds;
        private Player player;
        private Room room;
        private ItemConfirmationWindow confirmationWindow;
        private Mousecontroller mouse = new Mousecontroller();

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

        // Use the shared mouse controller when custom bindings are available.
        public void SetMouseController(Mousecontroller controller)
        {
            mouse = controller
                ?? throw new System.ArgumentNullException(nameof(controller));
        }

        public void SetPlayer(Player player)
        {
            this.player = player;
        }

        public void SetConfirmationWindow(
            ItemConfirmationWindow window)
        {
            confirmationWindow = window;
        }

        public void SetRoom(Room room)
        {
            this.room = room;
        }

        // Restore existing chests when revisiting a room.
        // Create a new chest only when entering a new room.
        public void SetRoom(Room room, string roomId)
        {
            this.room = room;

            if (roomChests.TryGetValue(
                roomId, out List<Chest> existingChests))
            {
                chests = existingChests;
                return;
            }

            chests = new List<Chest>();
            roomChests[roomId] = chests;

            CreateRandomChest();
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

        // Delegate spawn position calculations to ChestCreator.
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

        // Debug method that generates an item from the nearest
        // unopened chest without requiring mouse interaction.
        public bool ForceGenerateItem()
        {
            Chest nearestChest = FindNearestUnopenedChest();

            if (nearestChest == null)
            {
                return false;
            }

            return nearestChest.ForceGenerateItem();
        }

        private Chest FindNearestUnopenedChest()
        {
            if (player == null)
            {
                return null;
            }

            Chest nearestChest = null;
            float nearestDistance = float.MaxValue;

            Vector2 playerPosition = player.getPosition();

            foreach (Chest chest in chests)
            {
                if (chest.IsOpen)
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(
                    playerPosition, chest.Location);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestChest = chest;
                }
            }

            return nearestChest;
        }

        // Route mouse interaction to a single chest.
        private void HandleChestInteraction()
        {
            if (confirmationWindow != null && confirmationWindow.IsOpen)
            {
                return;
            }

            Vector2 mousePosition = mouse.RightClickPressed();

            if (mousePosition == Vector2.Zero)
            {
                return;
            }

            foreach (Chest chest in chests)
            {
                if (chest.TryInteract(mousePosition))
                {
                    // Prevent one interaction from opening multiple chests.
                    break;
                }
            }
        }

        public void Update(GameTime gameTime)
        {
            // Read interaction input once per frame.
            HandleChestInteraction();

            // Use a copy because a chest may remove itself during Update.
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
