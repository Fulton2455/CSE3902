
using System.Collections.Generic;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Manages the player's items, equipment, and collectible keys.
    public class Inventory : IKeyHolder
    {
        public const int MaxItems = 8;

        public List<IItem> Items = new List<IItem>();

        // Slot of the item the use-item key activates, chosen on the inventory screen.
        // -1 until the first item is collected.
        public int SelectedIndex { get; private set; } = -1;

        public IItem SelectedItem =>
            SelectedIndex >= 0 && SelectedIndex < Items.Count
                ? Items[SelectedIndex]
                : null;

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

            // The first item collected is selected so the use-item key works right away.
            if (SelectedItem == null)
            {
                SelectedIndex = Items.Count - 1;
            }

            // Only equip the sword after it has been added successfully.
            if (item is MagicSword)
            {
                CurrentSword = item;
            }

            return true;
        }

        // Selects the item in the given slot. Empty or out-of-range slots are ignored.
        public bool Select(int slot)
        {
            if (slot < 0 || slot >= Items.Count)
            {
                return false;
            }

            SelectedIndex = slot;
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

        public int KeyCount(LockType lockType)
        {
            keys.TryGetValue(lockType, out int count);
            return count;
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
