
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Handles chest interaction, item rewards, and chest state.
    public class Chest
    {
        public Vector2 Location;
        public bool IsOpen = false;

        private readonly Player player;
        private readonly ChestSprite chestSprite;
        private readonly Inventory inventory;
        private readonly ItemDatabase database;
        private readonly ChestManager chestManager;
        private readonly ItemConfirmationWindow confirmationWindow;

        private bool awaitingChoice = false;

        // Chest interaction and reward settings.
        private const int DiscardRupeeReward = 3;
        private const int OpenRange = 300;
        private const int Width = 48;
        private const int Height = 32;
        private const int MessageOffsetX = 24;
        private const int MessageOffsetY = 10;

        // If no confirmation window is provided,
        // items are given directly to the player.
        public Chest(
            Vector2 startingLocation,
            Inventory inventory,
            ItemDatabase database,
            Player player,
            ChestManager chestManager,
            ItemConfirmationWindow confirmationWindow = null)
        {
            Location = startingLocation;

            this.inventory = inventory;
            this.database = database;
            this.player = player;
            this.chestManager = chestManager;
            this.confirmationWindow = confirmationWindow;

            chestSprite = new ChestSprite();
        }

        public void Update(GameTime gameTime)
        {
            chestSprite.UpdateSprite(gameTime);

            // Wait for the player to keep or discard the item.
            if (awaitingChoice)
            {
                confirmationWindow.Update(gameTime);
                return;
            }

            // Remove chests when no more items are available.
            if (!database.HasItems)
            {
                chestManager.DeleteChest(this);
            }
        }

        public void InitializeSprite(Texture2D texture)
        {
            chestSprite.SetLocation(Location);
            chestSprite.Initialize(texture);
        }

        public Rectangle GetBounds()
        {
            return chestSprite.GetDestinationRectangle();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // GameWorld draws the confirmation window separately.
            chestSprite.Draw(spriteBatch);
        }

        // Receive interaction requests from ChestManager
        // instead of reading mouse input directly.
        public bool TryInteract(Vector2 interactionPosition)
        {
            bool windowBusy = confirmationWindow != null
                && confirmationWindow.IsOpen;

            if (IsOpen || awaitingChoice || windowBusy)
            {
                return false;
            }

            if (!database.HasItems)
            {
                return false;
            }

            if (!CanInteract(interactionPosition))
            {
                return false;
            }

            if (confirmationWindow != null)
            {
                return RequestItem();
            }

            if (!GiveItem())
            {
                return false;
            }

            player.CelebratePickup();

            return true;
        }

        // Check both the player's distance and interaction position.
        private bool CanInteract(Vector2 interactionPosition)
        {
            float distance = Vector2.Distance(
                player.getPosition(), Location);

            bool withinRange = distance <= OpenRange;

            bool withinBounds =
                interactionPosition.X >= Location.X &&
                interactionPosition.X <= Location.X + Width &&
                interactionPosition.Y >= Location.Y &&
                interactionPosition.Y <= Location.Y + Height;

            return withinRange && withinBounds;
        }

        // Select an item without removing it from the available pool.
        private bool RequestItem()
        {
            IItem item = database.RandomItem();

            if (item == null)
            {
                return false;
            }

            awaitingChoice = true;

            confirmationWindow.Open(
                item,
                KeepItem,
                DiscardItem,
                DiscardRupeeReward);

            return true;
        }

        private void KeepItem(IItem item)
        {
            awaitingChoice = false;

            if (!TryCollectItem(item))
            {
                return;
            }

            player.CelebratePickup();
            Achievements.ItemCollected();
        }

        // Exchange a discarded item for rupees.
        private void DiscardItem(IItem item)
        {
            awaitingChoice = false;

            if (!database.DiscardItem(item))
            {
                return;
            }

            player.BombCount++;
            player.RupeeCount += DiscardRupeeReward;

            Achievements.RupeeCollected(DiscardRupeeReward);

            ShowMessage(
                "Discarded " + item.Name +
                " (+" + DiscardRupeeReward + " rupees)",
                Color.Gray);

            OpenChest();
        }

        // Shared collection logic for direct pickup
        // and confirmation window interactions.
        private bool TryCollectItem(IItem item)
        {
            // Ensure the selected item is still available.
            if (item == null || !IsItemAvailable(item))
            {
                return false;
            }

            // Do not remove the item or open the chest
            // unless the inventory accepts the item.
            if (!inventory.AddItem(item))
            {
                ShowMessage("Inventory is full!", Color.Red);
                return false;
            }

            database.RemoveItem(item);
            player.BombCount++;

            ShowMessage(item.Name, Color.Gold);
            OpenChest();

            return true;
        }

        // Check whether the item is still in the available pool.
        private bool IsItemAvailable(IItem item)
        {
            foreach (IItem availableItem in database.Items)
            {
                if (object.ReferenceEquals(availableItem, item))
                {
                    return true;
                }
            }

            return false;
        }

        // Centralize chest state, animation, and achievement updates.
        private void OpenChest()
        {
            if (IsOpen)
            {
                return;
            }

            IsOpen = true;
            chestSprite.Open();

            Achievements.ChestOpened();
        }

        // Keep message positioning consistent for all chest rewards.
        private void ShowMessage(string message, Color color)
        {
            Vector2 messagePosition = new Vector2(
                Location.X + MessageOffsetX,
                Location.Y - MessageOffsetY);

            ChestMessage.Show(
                message,
                color,
                messagePosition);
        }

        // Debug method for generating items without mouse interaction.
        public bool ForceGenerateItem()
        {
            if (!database.HasItems)
            {
                player.BombCount++;
                return false;
            }

            if (!GiveItem())
            {
                return false;
            }

            Achievements.ItemCollected();

            return true;
        }

        private bool GiveItem()
        {
            IItem item = database.RandomItem();

            return TryCollectItem(item);
        }
    }
}
