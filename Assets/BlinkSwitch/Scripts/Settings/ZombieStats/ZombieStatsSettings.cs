namespace BlinkSwitch
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "ZombieStatsSettings", menuName = "Zombie/ZombieStatsSettings")]
    public sealed class ZombieStatsSettings : ScriptableObject
    {
        public float MaxHealth;
        public float StartHealth;
        public float Speed;
        public float RunningSpeed;
        public float Damage;
        public float DamageRange;
        public float DamageSpeed;
        public float RotationSpeed;
    }
}
