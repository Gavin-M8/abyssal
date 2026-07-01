using System.Collections.Generic;
using UnityEngine;

namespace Abyssal.World
{
    public class PlayerInventory : MonoBehaviour
    {
        private readonly Dictionary<ItemDefinition, int> _items = new Dictionary<ItemDefinition, int>();

        public void AddItem(ItemDefinition item, int amount)
        {
            if (item == null || amount <= 0)
            {
                return;
            }

            _items.TryGetValue(item, out int current);
            _items[item] = current + amount;

            Debug.Log($"[Inventory] +{amount} {item.displayName} (total: {_items[item]})");
        }

        public int GetCount(ItemDefinition item)
        {
            return item != null && _items.TryGetValue(item, out int count) ? count : 0;
        }
    }
}
