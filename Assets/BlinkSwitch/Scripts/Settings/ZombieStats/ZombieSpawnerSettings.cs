namespace BlinkSwitch
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "ZombieSpawnerSettings", menuName = "Zombie/ZombieSpawnerSettings")]
    public sealed class ZombieSpawnerSettings : ScriptableObject
    {
        public int ZombieCountOnStart;
        public int MaxSpawnedZombieAmount;
        public float DelayBetweenRounds;
        public float SpawnZombieDelay;
        public int MaxZombieAmount;
        public int ZombieAccumulation;
    }
}
