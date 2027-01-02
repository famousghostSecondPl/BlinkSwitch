namespace BlinkSwitch
{
    using System.Collections;
    using UnityEngine;

    public sealed class ZombieStats : MonoBehaviour
    {
        #region Inspector Variables
        [SerializeField] private ZombieStatsSettings _ZombieStatsSettings;
        #endregion Inspector Variables

        #region Public Variables
        public float Health;
        public float Speed;
        public bool IsAlive;
        public float Damage;
        public float DamageRange;
        public float DamageSpeed;
        public float RotationSpeed;
        #endregion Public Variables

        #region Public Methods
        public void RegisterDamage(float damage)
        {
            Health -= damage;
            Health = Mathf.Max(Health, 0.0f);
            if(Health <= 0.0f)
            {
                IsAlive = false;
            }
        }

        public void SetSpeed(float speed)
        {
            Speed = speed;
        }

        public void RestartHealth()
        {
            Health = _ZombieStatsSettings.StartHealth;
        }

        #endregion Public Methods

        #region Unity Methods
        private void Awake()
        {
            Health = _ZombieStatsSettings.StartHealth;
            Speed = _ZombieStatsSettings.Speed;
            DamageRange = _ZombieStatsSettings.DamageRange;
            DamageSpeed = _ZombieStatsSettings.DamageSpeed;
            RotationSpeed = _ZombieStatsSettings.RotationSpeed;
            IsAlive = true;
        }
        #endregion Unity Methods

        #region Private Variable
        #endregion Private Variable

        #region Private Methods

        #endregion Private Methods
    }
}
