using UnityEngine;

namespace Abyssal.Systems
{
    public class OxygenDamageHandler : MonoBehaviour
    {
        [SerializeField] private PlayerOxygenConfig _config;
        [SerializeField] private float _damageTickInterval = 1f;
        [SerializeField] private float _stubHealth = 100f;

        public float StubHealth => _stubHealth;

        private bool _isSuffocating;
        private float _tickTimer;
        private bool _hasLoggedDeath;

        private void OnEnable()
        {
            AbyssalEvents.PlayerSuffocationStarted += HandleSuffocationStarted;
            AbyssalEvents.PlayerSuffocationStopped += HandleSuffocationStopped;
        }

        private void OnDisable()
        {
            AbyssalEvents.PlayerSuffocationStarted -= HandleSuffocationStarted;
            AbyssalEvents.PlayerSuffocationStopped -= HandleSuffocationStopped;
        }

        private void HandleSuffocationStarted()
        {
            _isSuffocating = true;
            _tickTimer = 0f;
        }

        private void HandleSuffocationStopped()
        {
            _isSuffocating = false;
            _tickTimer = 0f;
        }

        private void Update()
        {
            if (_config == null)
            {
                return;
            }

            if (!_isSuffocating || _stubHealth <= 0f)
            {
                return;
            }

            _tickTimer += Time.deltaTime;

            if (_tickTimer >= _damageTickInterval)
            {
                _tickTimer -= _damageTickInterval;

                float damage = _config.suffocationDamagePerSecond * _damageTickInterval;
                _stubHealth = Mathf.Max(0f, _stubHealth - damage);

                Debug.Log($"{nameof(OxygenDamageHandler)}: suffocation damage tick of {damage}. Stub health now {_stubHealth}.", this);
                AbyssalEvents.RaisePlayerSuffocationDamageTick(damage);

                if (_stubHealth <= 0f && !_hasLoggedDeath)
                {
                    _hasLoggedDeath = true;
                    Debug.Log($"{nameof(OxygenDamageHandler)}: player would die here.", this);
                }
            }
        }

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogWarning($"{nameof(OxygenDamageHandler)} on {name} is missing a {nameof(PlayerOxygenConfig)}. Disabling component.", this);
                enabled = false;
            }
        }
    }
}
