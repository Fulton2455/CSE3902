using System;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    // Item use plus mana regeneration (mana is what items spend).
    public class PlayerItems
    {
        private const float ManaRegenIntervalSeconds = 1f;

        private readonly Player p;

        public PlayerItems(Player player)
        {
            p = player;
        }

        public void Update(GameTime gameTime)
        {
            RegenerateMana(gameTime);
        }

        internal void RegenerateMana(GameTime gameTime)
        {
            if (p.mana >= Player.MaxMana)
            {
                p.mana = Player.MaxMana;
                p.manaRegenerationTimer = 0f;
                return;
            }

            p.manaRegenerationTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (p.manaRegenerationTimer < ManaRegenIntervalSeconds)
                return;

            int regenerated = (int)(p.manaRegenerationTimer * Player.ManaRegenerationRate);
            p.mana = Math.Min(p.mana + regenerated, Player.MaxMana);
            p.manaRegenerationTimer %= ManaRegenIntervalSeconds;
        }

        public void UseItem(GameTime gameTime)
        {
            int slot = p.Keyboard.items();
            if (slot < 0 || slot >= p.inventory.items.Count)
                return;

            Iitem item = p.inventory.items[slot];
            if (!item.IsOffCooldown)
                return;

            item.Use(p, gameTime);
            p.PlayUseItemPose();
            p.inventoryHUD.FlashSlot(slot);
        }

        public void ForceChestItem()
        {
            var chests = p.chestManager.chests;
            if (chests.Count == 0)
                return;

            chests[0].ForceGenerateItem();
        }
    }
}