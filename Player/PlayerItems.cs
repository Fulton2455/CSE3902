
using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    // Handles player item usage and mana regeneration.
    public class PlayerItems
    {
        private const float ManaRegenIntervalSeconds = 1f;

        private readonly Player player;

        public PlayerItems(Player player)
        {
            this.player = player;
        }

        public void Update(GameTime gameTime)
        {
            RegenerateMana(gameTime);
        }

        // Regenerate mana at fixed intervals without exceeding MaxMana.
        internal void RegenerateMana(GameTime gameTime)
        {
            if (player.mana >= Player.MaxMana)
            {
                player.mana = Player.MaxMana;
                player.manaRegenerationTimer = 0f;
                return;
            }

            player.manaRegenerationTimer +=
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (player.manaRegenerationTimer < ManaRegenIntervalSeconds)
            {
                return;
            }

            int regenerated = (int)(
                player.manaRegenerationTimer *
                Player.ManaRegenerationRate);

            player.mana = Math.Min(
                player.mana + regenerated,
                Player.MaxMana);

            // Preserve the remaining time for the next regeneration.
            player.manaRegenerationTimer %= ManaRegenIntervalSeconds;
        }

        // The use-item key activates the item selected on the inventory screen.
        public void UseItem(GameTime gameTime)
        {
            if (!player.Keyboard.UseItemPressed())
            {
                return;
            }

            IItem item = player.inventory.SelectedItem;

            if (item == null || !item.IsOffCooldown)
            {
                return;
            }

            item.Use(player, gameTime);
            PlayItemFeedback();
        }

        // Keep animation and HUD feedback separate from item usage.
        private void PlayItemFeedback()
        {
            player.PlayUseItemPose();
            player.inventoryHUD.FlashItemBox();
        }

        // Debug method for generating an item without mouse interaction.
        public void ForceChestItem()
        {
            var chests = player.chestManager.Chests;

            if (chests.Count == 0)
            {
                return;
            }

            chests[0].ForceGenerateItem();
        }
    }
}
