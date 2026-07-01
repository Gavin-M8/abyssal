using UnityEngine;
using UnityEngine.Tilemaps;

namespace Abyssal.World
{
    [CreateAssetMenu(menuName = "Abyssal/Tile Definition", fileName = "NewTileDefinition")]
    public class TileDefinition : ScriptableObject
    {
        [Tooltip("The Tilemap TileBase this definition maps to. Used both for placing and for looking up what was dug.")]
        public TileBase tile;

        public string tileId;

        [Header("Digging Reward")]
        public ItemDefinition resourceItem;
        public int resourceAmount = 1;

        [Header("Placing")]
        [Tooltip("Whether this tile can be placed by the player (some tiles may be dig-only).")]
        public bool placeable = true;
    }
}
