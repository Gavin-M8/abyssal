using System;

namespace Abyssal.Systems
{
    // NOTE: This is a static/global event bus. Subscribers MUST unsubscribe in
    // OnDisable/OnDestroy to avoid leaking references to destroyed objects.
    public static class AbyssalEvents
    {
        public static event Action<OxygenChangedArgs> OxygenChanged;
        public static event Action PlayerSuffocationStarted;
        public static event Action PlayerSuffocationStopped;
        public static event Action<float> PlayerSuffocationDamageTick;

        public static void RaiseOxygenChanged(OxygenChangedArgs args)
        {
            OxygenChanged?.Invoke(args);
        }

        public static void RaisePlayerSuffocationStarted()
        {
            PlayerSuffocationStarted?.Invoke();
        }

        public static void RaisePlayerSuffocationStopped()
        {
            PlayerSuffocationStopped?.Invoke();
        }

        public static void RaisePlayerSuffocationDamageTick(float amount)
        {
            PlayerSuffocationDamageTick?.Invoke(amount);
        }
    }

    public readonly struct OxygenChangedArgs
    {
        public readonly float Current;
        public readonly float Max;
        public readonly float Normalized;

        public OxygenChangedArgs(float current, float max)
        {
            Current = current;
            Max = max;
            Normalized = max > 0f ? current / max : 0f;
        }
    }
}
