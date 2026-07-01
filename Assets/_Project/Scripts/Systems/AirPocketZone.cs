using UnityEngine;

namespace Abyssal.Systems
{
    [RequireComponent(typeof(Collider2D))]
    public class AirPocketZone : MonoBehaviour
    {
        [SerializeField] private string _playerTag = "Player";

        private Collider2D _collider;

        // Only one player exists in the vertical slice, so a single cached reference
        // is the simplest viable approach (no need for a dictionary keyed by collider).
        private OxygenSystem _cachedOxygenSystem;
        private bool _warnedMissingOxygenSystem;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            EnsureTrigger();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_collider == null)
            {
                _collider = GetComponent<Collider2D>();
            }

            EnsureTrigger();
        }
#endif

        private void EnsureTrigger()
        {
            if (_collider == null)
            {
                return;
            }

            // A non-trigger air pocket collider would simply act as a solid wall bug that's
            // easy to miss in the Editor. Auto-fixing with a warning is safer UX than silently
            // leaving a broken zone for the human to debug blind.
            if (!_collider.isTrigger)
            {
                Debug.LogWarning($"{nameof(AirPocketZone)} on {name} had a non-trigger Collider2D. Auto-setting isTrigger = true.", this);
                _collider.isTrigger = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(_playerTag))
            {
                return;
            }

            OxygenSystem oxygenSystem = other.GetComponentInParent<OxygenSystem>();
            if (oxygenSystem == null)
            {
                if (!_warnedMissingOxygenSystem)
                {
                    Debug.LogWarning($"{nameof(AirPocketZone)} on {name}: player object has no {nameof(OxygenSystem)}.", this);
                    _warnedMissingOxygenSystem = true;
                }
                return;
            }

            _cachedOxygenSystem = oxygenSystem;
            _cachedOxygenSystem.NotifyAirPocketEnter();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag(_playerTag))
            {
                return;
            }

            if (_cachedOxygenSystem != null)
            {
                _cachedOxygenSystem.NotifyAirPocketExit();
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Collider2D col = _collider != null ? _collider : GetComponent<Collider2D>();
            if (col == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;
            Bounds bounds = col.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
#endif
    }
}
