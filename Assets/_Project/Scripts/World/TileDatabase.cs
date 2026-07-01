using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Abyssal.World
{
    [CreateAssetMenu(menuName = "Abyssal/Tile Database", fileName = "TileDatabase")]
    public class TileDatabase : ScriptableObject
    {
        public List<TileDefinition> tileDefinitions = new List<TileDefinition>();

        private Dictionary<TileBase, TileDefinition> _lookup;

        public TileDefinition GetDefinition(TileBase tile)
        {
            if (tile == null)
            {
                return null;
            }

            if (_lookup == null)
            {
                BuildLookup();
            }

            _lookup.TryGetValue(tile, out TileDefinition definition);
            return definition;
        }

        private void BuildLookup()
        {
            _lookup = new Dictionary<TileBase, TileDefinition>();
            foreach (TileDefinition def in tileDefinitions)
            {
                if (def != null && def.tile != null && !_lookup.ContainsKey(def.tile))
                {
                    _lookup.Add(def.tile, def);
                }
            }
        }

        private void OnValidate()
        {
            _lookup = null;
        }
    }
}
