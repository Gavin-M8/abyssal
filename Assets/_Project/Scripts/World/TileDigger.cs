using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using Abyssal.World;

namespace Abyssal.World
{
    [RequireComponent(typeof(PlayerInventory))]
    public class TileDigger : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Tilemap _terrainTilemap;
        [SerializeField] private TileDatabase _tileDatabase;

        [Header("Reach")]
        [Tooltip("Max distance from the player, in world units, that a tile can be dug or placed.")]
        [SerializeField] private float _reachRadius = 3f;

        [Header("Placing (stub)")]
        [Tooltip("Hardcoded tile the player 'has selected' until inventory/UI exists.")]
        [SerializeField] private TileDefinition _selectedTileToPlace;

        private PlayerInventory _inventory;
        private Camera _camera;

        private void Awake()
        {
            _inventory = GetComponent<PlayerInventory>();
            _camera = Camera.main;
        }

        private void Update()
        {
            if (_terrainTilemap == null || _tileDatabase == null || _camera == null)
            {
                return;
            }

            Vector3Int targetCell = GetTargetCell();

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame)
            {
                Dig(targetCell);
            }
            else if (mouse.rightButton.wasPressedThisFrame)
            {
                Place(targetCell);
            }
        }

        private Vector3Int GetTargetCell()
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPos = _camera.ScreenToWorldPoint(mouseScreenPos);
            mouseWorldPos.z = 0f;

            Vector2 playerPos = transform.position;
            Vector2 toMouse = (Vector2)mouseWorldPos - playerPos;
            Vector2 clamped = Vector2.ClampMagnitude(toMouse, _reachRadius);
            Vector2 targetWorldPos = playerPos + clamped;

            return _terrainTilemap.WorldToCell(targetWorldPos);
        }

        private void Dig(Vector3Int cell)
        {
            TileBase existingTile = _terrainTilemap.GetTile(cell);
            if (existingTile == null)
            {
                return;
            }

            TileDefinition definition = _tileDatabase.GetDefinition(existingTile);
            _terrainTilemap.SetTile(cell, null);

            if (definition != null && definition.resourceItem != null)
            {
                _inventory.AddItem(definition.resourceItem, definition.resourceAmount);
            }
        }

        private void Place(Vector3Int cell)
        {
            if (_selectedTileToPlace == null || !_selectedTileToPlace.placeable)
            {
                return;
            }

            if (_terrainTilemap.GetTile(cell) != null)
            {
                return;
            }

            _terrainTilemap.SetTile(cell, _selectedTileToPlace.tile);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, _reachRadius);
        }
#endif
    }
}
