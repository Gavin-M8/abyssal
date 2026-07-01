using UnityEngine;

namespace Abyssal.Systems
{
    [CreateAssetMenu(menuName = "Abyssal/Oxygen Config", fileName = "PlayerOxygenConfig")]
    public class PlayerOxygenConfig : ScriptableObject
    {
        [Header("Capacity")]
        public float maxOxygen = 100f;

        [Header("Rates")]
        public float drainRatePerSecond = 2f;
        public float refillRatePerSecond = 20f;

        [Header("Suffocation")]
        public float suffocationDamagePerSecond = 10f;

        [Header("Gear")]
        [Tooltip("Multiplies effective drain resistance; higher values mean slower drain (e.g. rebreather gear).")]
        public float rebreatherMultiplier = 1f;
    }
}
