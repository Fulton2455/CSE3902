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
        public bool isOpen = false;

        private Player player;
        private Mousecontroller Mouse;
        private ChestSprite ChestSprite1;
        private Inventory inventory;
        private itemDatabase database;
        private chestManager chestManager;
        private ItemConfirmationWindow confirmationWindow;
        private bool awaitingChoice = false;

        // Rupees the player receives for discarding a chest item. Change to rebalance.
        private const int DiscardRupeeReward = 3;

        // confirmationWindow is optional: if it is null the chest gives items immediately, as before.
        public Chest(Vector2 startingLocation, Inventory inventory, itemDatabase database, Player player, chestManager chestManager,
            ItemConfirmationWindow confirmationWindow = null)
        {
            this.confirmationWindow = confirmationWindow;
            Location = startingLocation;
            ChestSprite1 = new ChestSprite();
            Mouse = new Mousecontroller();
            this.player = player;
            this.chestManager = chestManager;

            this.inventory = inventory;
            this.database = database;
        }

        public void Update(GameTime gameTime)
        {


            ChestSprite1.UpdateSprite(gameTime);

            if (awaitingChoice)
            {
                confirmationWindow.Update(gameTime);
                return;
            }

            generateItem();
        }
        public void InitializeSprite(Texture2D texture)
        {
            ChestSprite1.SetLocation(Location);

            ChestSprite1.Initialize(texture);
        }
        public Rectangle GetBounds()
        {
            return ChestSprite1.GetDestinationRectangle();
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            // The confirmation window is drawn by GameWorld so it appears above everything.
            ChestSprite1.Draw(spriteBatch);
        }
        public void generateItem()
        {
            if (database.items.Count == 0)
            {
                chestManager.deleteChest(this);
                inventory.addCompass();
                inventory.addCompass();
                return;

            }
            Vector2 mousePosition = Mouse.RightClickPressed();

            bool windowBusy = confirmationWindow != null && confirmationWindow.IsOpen;

            if (mousePosition != Vector2.Zero && !isOpen && !windowBusy)
            {
                float distance = Vector2.Distance(player.getPosition(), Location);
                if (distance <= 300 &&
                    mousePosition.X >= Location.X &&
                    mousePosition.X <= Location.X + 48 &&
                    mousePosition.Y >= Location.Y &&
                    mousePosition.Y <= Location.Y + 32)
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
            Iitem item = database.RandomItem();
            awaitingChoice = true;
            confirmationWindow.Open(item, KeepItem, DiscardItem, DiscardRupeeReward);
        }

        private void KeepItem(Iitem item)
        {
            awaitingChoice = false;
            player.BombCount++;
            inventory.AddItem(item);
            database.items.Remove(item);

            ChestMessage.Show(item.Name, Color.Gold,
                new Vector2(Location.X + 24, Location.Y - 10));
            OpenChest();
            player.CelebratePickup();
            Achievements.ItemCollected();
        }

        // Discarded items are removed from the pool for good, and the chest opens empty.
        private void DiscardItem(Iitem item)
        {
            awaitingChoice = false;
            player.BombCount++;
            database.items.Remove(item);
            database.refusedItems.Add(item);
            Achievements.RupeeCollected(3);
            player.RupeeCount += DiscardRupeeReward;

            ChestMessage.Show("Discarded " + item.Name + " (+" + DiscardRupeeReward + " rupees)", Color.Gray,
                new Vector2(Location.X + 24, Location.Y - 10));
            OpenChest();
        }

        private void OpenChest()
        {
            if (!isOpen)
            {
                isOpen = true;
                ChestSprite1.Open();
                Achievements.ChestOpened();
            }
        }
        //test methods
        public bool ForceGenerateItem()
        {
            if (database.items.Count == 0)
            {
                player.BombCount++;

                inventory.addCompass();
                return false;
            }

            GiveItem();
            Achievements.ItemCollected();
            return true;
        }


        private void GiveItem()
        {
            player.BombCount++;

            Iitem item = database.RandomItem();
            inventory.AddItem(item);
            database.items.Remove(item);

            ChestMessage.Show(item.Name, Color.Gold,
                new Vector2(Location.X + 24, Location.Y - 10));

            if (!isOpen)
            {
                isOpen = true;
                ChestSprite1.Open();
            }
        }

    }
}