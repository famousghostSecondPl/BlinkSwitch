namespace BlinkSwitch
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public sealed class ZombieManager : MonoBehaviour
    {
        #region Inspector Variables
        [SerializeField] private ZombieSpawnerSettings _ZombieSpawnerSettings;
        [SerializeField] private Zombie _ZombiePrefab;
        [SerializeField] private List<GameObject> _SpawningPoints;
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Unity Methods
        void Start()
        {
            _ShouldSpawn = true;
            _SpawnCount = 0;
            _KilledPerRoundZombies = 0;
            _ZombiesPerRound = 0;
            _CurrentRound = 1;
            _ZombiesPerRound += _ZombieSpawnerSettings.ZombieAccumulation;
        }

        void Update()
        {
            if (_KilledPerRoundZombies >= _ZombiesPerRound)
            {
                _SpawnCount = 0;
                _KilledPerRoundZombies = 0;
                _CurrentRound++;
                _ZombiesPerRound += _ZombieSpawnerSettings.ZombieAccumulation;
                _ShouldSpawn = true;
                StopCoroutine(SpawnZombies());
                Debug.Log($"Current round = {_CurrentRound}");
                Debug.Log($"Killed Zombies = {_KilledZombies}");
            }
            if (_ShouldSpawn)
            {
                StartCoroutine(SpawnZombies());
                _ShouldSpawn = false;
            }
        }
        #endregion Unity Methods

        #region Private Methods
        private IEnumerator SpawnZombies()
        {
            while(_SpawnCount < _ZombiesPerRound)
            {
                var randomSpawnPointIndex = Random.RandomRange(0, _SpawningPoints.Count-1);
                yield return new WaitForSeconds(_ZombieSpawnerSettings.SpawnZombieDelay);
                var spawner = _SpawningPoints[randomSpawnPointIndex];
                if (_ZombieList.Count <= _ZombieSpawnerSettings.MaxSpawnedZombieAmount)
                {
                    _ZombieList.Add(Instantiate(_ZombiePrefab, spawner.transform));
                    _SpawnCount++;
                    _ZombieList.Last().UpdateKilledZombies += UpdateKilledZombies;
                }
                else
                {
                    if(CheckIfCanSpawnZombie())
                    {
                        _SpawnCount++;
                    }
                }
                
            }
        }

        private bool CheckIfCanSpawnZombie()
        {
            foreach (var zombie in _ZombieList)
            {
                if (!zombie.isActiveAndEnabled)
                {
                    var randomSpawnPointIndex = Random.RandomRange(0, _SpawningPoints.Count - 1);
                    var spawner = _SpawningPoints[randomSpawnPointIndex];
                    zombie.transform.SetPositionAndRotation(spawner.transform.position, spawner.transform.rotation);
                    zombie.gameObject.SetActive(true);
                    zombie.RestartStats();
                    zombie.UpdateKilledZombies += UpdateKilledZombies;
                    return true;
                }
            }
            return false;
        }

        private void UpdateKilledZombies()
        {
            _KilledPerRoundZombies++;
            _KilledZombies++;
        }
        #endregion Private Methods

        #region Private Variables
        private List<Zombie> _ZombieList = new List<Zombie>();
        private int _SpawnCount;
        private bool _ShouldSpawn;
        private int _ZombiesPerRound;
        private int _CurrentRound;
        private int _KilledPerRoundZombies;
        private int _KilledZombies;
        #endregion Private Variables
    }
}
