using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    public class Inventory : IKeyHolder
    {
        private const int MaxItems = 8;

        public List<IItem> Items = new List<IItem>();

        public bool HaveCompass = false;
        public bool HaveMap = false;

        public List<Bomb> Bombs = new List<Bomb>();
        public IItem CurrentSword { get; private set; }
        private readonly Dictionary<LockType, int> keys = new Dictionary<LockType, int>();

        public void AddItem(IItem item)
        {
            if (Items.Count < MaxItems)
            {
                Items.Add(item);
            }
            if (item is MagicSword)
            {
                CurrentSword = item;
            }
        }

        public void AddCompass()
        {
            HaveCompass = true;
        }
        public void AddMap()
        {
            HaveMap = true;
        }
        public void ResetItems()
        {
            foreach (IItem item in Items)
            {
                item.CooldownReset();
            }
        }
        public void ResetItemToggle()
        {
            foreach (IItem item in Items)
            {
                item.ResetToggle();
            }
        }

        public void AddKey(LockType lockType)
        {
            keys.TryGetValue(lockType, out int count);
            keys[lockType] = count + 1;

        }

        public bool HasKey(LockType lockType)
        {
            return keys.TryGetValue(lockType, out int count) && count > 0;
        }

        public void ConsumeKey(LockType lockType)
        {
            if (keys.TryGetValue(lockType, out int count) && count > 0)
                keys[lockType] = count - 1;
        }
    }
}