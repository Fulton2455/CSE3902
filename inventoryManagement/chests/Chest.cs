using _3902sprint0;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3902sprint0
{
    public class Chest
    {
        public Vector2 Location;
        public bool IsOpen = false;

        private Player player;
        private Mousecontroller mouse;
        private ChestSprite chestSprite;
        private Inventory inventory;
        private ItemDatabase database;
        private ChestManager chestManager;
        private ItemConfirmationWindow confirmationWindow;
        private bool awaitingChoice = false;

        // Rupees the player receives for discarding a chest item. Change to rebalance.
        private const int DiscardRupeeReward = 3;

        private const int OpenRange = 300;
        private const int Width = 48;
        private const int Height = 32;
        private const int MessageOffsetX = 24;
        private const int MessageOffsetY = 10;

        // confirmationWindow is optional: if it is null the chest gives items immediately, as before.
        public Chest(Vector2 startingLocation, Inventory inventory, ItemDatabase database, Player player, ChestManager chestManager,
            ItemConfirmationWindow confirmationWindow = null)
        {
            this.confirmationWindow = confirmationWindow;
            Location = startingLocation;
            chestSprite = new ChestSprite();
            mouse = new Mousecontroller();
            this.player = player;
            this.chestManager = chestManager;

            this.inventory = inventory;
            this.database = database;
        }

        public void Update(GameTime gameTime)
        {


            chestSprite.UpdateSprite(gameTime);

            if (awaitingChoice)
            {
                confirmationWindow.Update(gameTime);
                return;
            }

            GenerateItem();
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
            // The confirmation window is drawn by GameWorld so it appears above everything.
            chestSprite.Draw(spriteBatch);
        }
        public void GenerateItem()
        {
            if (database.Items.Count == 0)
            {
                chestManager.DeleteChest(this);
                inventory.AddCompass();
                inventory.AddCompass();
                return;

            }
            Vector2 mousePosition = mouse.RightClickPressed();

            bool windowBusy = confirmationWindow != null && confirmationWindow.IsOpen;

            if (mousePosition != Vector2.Zero && !IsOpen && !windowBusy)
            {
                float distance = Vector2.Distance(player.getPosition(), Location);
                if (distance <= OpenRange &&
                    mousePosition.X >= Location.X &&
                    mousePosition.X <= Location.X + Width &&
                    mousePosition.Y >= Location.Y &&
                    mousePosition.Y <= Location.Y + Height)
                {
                    if (confirmationWindow != null)
                        RequestItem();
                    else
                    {
                        GiveItem();
                        player.CelebratePickup();
                    }
                }
            }
        }

        // Rolls an item but does not hand it over until the player confirms.
        private void RequestItem()
        {
            IItem item = database.RandomItem();
            awaitingChoice = true;
            confirmationWindow.Open(item, KeepItem, DiscardItem, DiscardRupeeReward);
        }

        private void KeepItem(IItem item)
        {
            awaitingChoice = false;
            player.BombCount++;
            inventory.AddItem(item);
            database.Items.Remove(item);

            ChestMessage.Show(item.Name, Color.Gold,
                new Vector2(Location.X + MessageOffsetX, Location.Y - MessageOffsetY));
            OpenChest();
            player.CelebratePickup();
            Achievements.ItemCollected();
        }

        // Discarded items are removed from the pool for good, and the chest opens empty.
        private void DiscardItem(IItem item)
        {
            awaitingChoice = false;
            player.BombCount++;
            database.Items.Remove(item);
            database.RefusedItems.Add(item);
            Achievements.RupeeCollected(DiscardRupeeReward);
            player.RupeeCount += DiscardRupeeReward;

            ChestMessage.Show("Discarded " + item.Name + " (+" + DiscardRupeeReward + " rupees)", Color.Gray,
                new Vector2(Location.X + MessageOffsetX, Location.Y - MessageOffsetY));
            OpenChest();
        }

        private void OpenChest()
        {
            if (!IsOpen)
            {
                IsOpen = true;
                chestSprite.Open();
                Achievements.ChestOpened();
            }
        }
        //test methods
        public bool ForceGenerateItem()
        {
            if (database.Items.Count == 0)
            {
                player.BombCount++;

                inventory.AddCompass();
                return false;
            }

            GiveItem();
            Achievements.ItemCollected();
            return true;
        }


        private void GiveItem()
        {
            player.BombCount++;

            IItem item = database.RandomItem();
            inventory.AddItem(item);
            database.Items.Remove(item);

            ChestMessage.Show(item.Name, Color.Gold,
                new Vector2(Location.X + MessageOffsetX, Location.Y - MessageOffsetY));

            if (!IsOpen)
            {
                IsOpen = true;
                chestSprite.Open();
            }
        }

    }
}