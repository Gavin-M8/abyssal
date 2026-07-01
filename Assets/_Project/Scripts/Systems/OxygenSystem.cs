using UnityEngine;

namespace Abyssal.Systems
{
    public class OxygenSystem : MonoBehaviour
    {
        [SerializeField] private PlayerOxygenConfig _config;

        public float CurrentOxygen { get; private set; }
        public float MaxOxygen => _config != null ? _config.maxOxygen : 0f;
        public float Normalized => MaxOxygen > 0f ? CurrentOxygen / MaxOxygen : 0f;
        public bool IsSuffocating { get; private set; }

        // Overlap count, not a bool, so multiple overlapping air pockets are handled correctly.
        private int _airPocketOverlapCount;

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogWarning($"{nameof(OxygenSystem)} on {name} is missing a {nameof(PlayerOxygenConfig)}. Disabling component.", this);
                enabled = false;
                return;
            }

            CurrentOxygen = _config.maxOxygen;
        }

        private void Update()
        {
            if (_config == null)
            {
                return;
            }

            float dt = Mathf.Min(Time.deltaTime, 0.25f);
            float previousOxygen = CurrentOxygen;

            if (_airPocketOverlapCount > 0)
            {
                CurrentOxygen = Mathf.Min(_config.maxOxygen, CurrentOxygen + _config.refillRatePerSecond * dt);
            }
            else
            {
                float effectiveDrainRate = _config.drainRatePerSecond / Mathf.Max(_config.rebreatherMultiplier, 0.0001f);
                CurrentOxygen = Mathf.Max(0f, CurrentOxygen - effectiveDrainRate * dt);
            }

            if (!Mathf.Approximately(CurrentOxygen, previousOxygen))
            {
                AbyssalEvents.RaiseOxygenChanged(new OxygenChangedArgs(CurrentOxygen, _config.maxOxygen));
            }

            bool isNowSuffocating = CurrentOxygen <= 0f;
            if (isNowSuffocating && !IsSuffocating)
            {
                IsSuffocating = true;
                AbyssalEvents.RaisePlayerSuffocationStarted();
            }
            else if (!isNowSuffocating && IsSuffocating)
            {
                IsSuffocating = false;
                AbyssalEvents.RaisePlayerSuffocationStopped();
            }
        }

        public void NotifyAirPocketEnter()
        {
            _airPocketOverlapCount++;
        }

        public void NotifyAirPocketExit()
        {
            _airPocketOverlapCount = Mathf.Max(0, _airPocketOverlapCount - 1);
        }

        public void Refill(float amount)
        {
            if (_config == null || amount <= 0f)
            {
                return;
            }

            float previousOxygen = CurrentOxygen;
            CurrentOxygen = Mathf.Min(_config.maxOxygen, CurrentOxygen + amount);

            if (!Mathf.Approximately(CurrentOxygen, previousOxygen))
            {
                AbyssalEvents.RaiseOxygenChanged(new OxygenChangedArgs(CurrentOxygen, _config.maxOxygen));
            }
        }
    }
}
