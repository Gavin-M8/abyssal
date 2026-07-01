using UnityEngine;

namespace Abyssal.World
{
    [CreateAssetMenu(menuName = "Abyssal/Item Definition", fileName = "NewItemDefinition")]
    public class ItemDefinition : ScriptableObject
    {
        public string itemId;
        public string displayName;
        public Sprite icon;
    }
}
