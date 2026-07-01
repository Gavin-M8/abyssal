using UnityEngine;
using UnityEngine.Tilemaps;

namespace Abyssal.World
{
    public class TestAreaGenerator : MonoBehaviour
    {
        [SerializeField] private Tilemap _terrainTilemap;
        [SerializeField] private TileDefinition _fillTile;

        [Header("Area")]
        [SerializeField] private int _width = 20;
        [SerializeField] private int _height = 5;
        [Tooltip("Bottom-left cell of the generated area, in tile coordinates.")]
        [SerializeField] private Vector3Int _origin = new Vector3Int(-10, -8, 0);

        private void Start()
        {
            Generate();
        }

        private void Generate()
        {
            if (_terrainTilemap == null || _fillTile == null || _fillTile.tile == null)
            {
                Debug.LogWarning("[TestAreaGenerator] Missing terrain tilemap or fill tile definition; skipping generation.");
                return;
            }

            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    Vector3Int cell = _origin + new Vector3Int(x, y, 0);
                    _terrainTilemap.SetTile(cell, _fillTile.tile);
                }
            }
        }
    }
}
