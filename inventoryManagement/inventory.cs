
using System.Collections.Generic;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Manages the player's items, equipment, and collectible keys.
    public class Inventory : IKeyHolder
    {
        private const int MaxItems = 8;

        public List<IItem> Items = new List<IItem>();

        public bool HaveCompass = false;
        public bool HaveMap = false;

        public List<Bomb> Bombs = new List<Bomb>();
        public IItem CurrentSword { get; private set; }

        // Stores the number of keys available for each lock type.
        private readonly Dictionary<LockType, int> keys =
            new Dictionary<LockType, int>();

        public bool IsFull => Items.Count >= MaxItems;

        // Returns true only when the item is successfully added.
        public bool AddItem(IItem item)
        {
            if (item == null || IsFull)
            {
                return false;
            }

            Items.Add(item);

            // Only equip the sword after it has been added successfully.
            if (item is MagicSword)
            {
                CurrentSword = item;
            }

            return true;
        }

        public void AddCompass()
        {
            HaveCompass = true;
        }

        public void AddMap()
        {
            HaveMap = true;
        }

        // Reset the cooldowns of all items in the inventory.
        public void ResetItems()
        {
            foreach (IItem item in Items)
            {
                item.CooldownReset();
            }
        }

        // Reset the toggle state of all inventory items.
        public void ResetItemToggle()
        {
            foreach (IItem item in Items)
            {
                item.ResetToggle();
            }
        }

        // Key management for different lock types.
        public void AddKey(LockType lockType)
        {
            keys.TryGetValue(lockType, out int count);
            keys[lockType] = count + 1;
        }

        public bool HasKey(LockType lockType)
        {
            return keys.TryGetValue(lockType, out int count)
                && count > 0;
        }

        public void ConsumeKey(LockType lockType)
        {
            // Prevent the key count from becoming negative.
            if (keys.TryGetValue(lockType, out int count)
                && count > 0)
            {
                keys[lockType] = count - 1;
            }
        }
    }
}
