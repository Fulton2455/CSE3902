
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Manages available items and items discarded by the player.
    public class ItemDatabase
    {
        private readonly List<IItem> items =
            new List<IItem>();

        private readonly List<IItem> refusedItems =
            new List<IItem>();

        private readonly Random random = new Random();

        // Allow other classes to read items without modifying the lists.
        public IReadOnlyList<IItem> Items => items.AsReadOnly();

        public IReadOnlyList<IItem> RefusedItems =>
            refusedItems.AsReadOnly();

        public bool HasItems => items.Count > 0;

        public ItemDatabase(
            Texture2D magicSwordTexture,
            Texture2D fireScrollTexture,
            fireballManager fireballManager,
            Texture2D shieldOfInvulnerabilityTexture,
            Texture2D robeOfInvisibilityTexture,
            Texture2D panaceaTexture,
            Texture2D magicArmorTexture,
            Texture2D deckOfCardsTexture,
            Texture2D boomerangTexture,
            BoomerangManager boomerangManager)
        {
            InitializeItems(
                magicSwordTexture,
                fireScrollTexture,
                fireballManager,
                shieldOfInvulnerabilityTexture,
                robeOfInvisibilityTexture,
                panaceaTexture,
                magicArmorTexture,
                deckOfCardsTexture,
                boomerangTexture,
                boomerangManager);
        }

        // Populate the item pool with all available item types.
        private void InitializeItems(
            Texture2D magicSwordTexture,
            Texture2D fireScrollTexture,
            fireballManager fireballManager,
            Texture2D shieldOfInvulnerabilityTexture,
            Texture2D robeOfInvisibilityTexture,
            Texture2D panaceaTexture,
            Texture2D magicArmorTexture,
            Texture2D deckOfCardsTexture,
            Texture2D boomerangTexture,
            BoomerangManager boomerangManager)
        {
            items.Add(new MagicSword(magicSwordTexture));

            items.Add(new FireScrollBlast(
                fireScrollTexture, fireballManager));

            items.Add(new ShieldOfInvulnerability(
                shieldOfInvulnerabilityTexture));

            items.Add(new FireScrollDart(
                fireScrollTexture, fireballManager));

            items.Add(new MagicAttackSword(magicSwordTexture));

            items.Add(new RobeOfInvisibility(
                robeOfInvisibilityTexture));

            items.Add(new PanaceaBottle(panaceaTexture));

            items.Add(new MagicArmor(magicArmorTexture));

            items.Add(new DeckOfCards(
                deckOfCardsTexture, fireballManager));

            items.Add(new BoomerangItem(
                boomerangTexture, boomerangManager));
        }

        // Select a random item without removing it from the pool.
        public IItem RandomItem()
        {
            if (!HasItems)
            {
                return null;
            }

            int index = random.Next(items.Count);

            return items[index];
        }

        // Remove an item after it has been successfully collected.
        public bool RemoveItem(IItem item)
        {
            return items.Remove(item);
        }

        // Move an item from the available pool to the discarded list.
        public bool DiscardItem(IItem item)
        {
            if (!RemoveItem(item))
            {
                return false;
            }

            refusedItems.Add(item);

            return true;
        }
    }
}
