namespace BlinkSwitch
{

    using UnityEngine;
    using UnityEngine.Timeline;

    public sealed class Zombie : MonoBehaviour
    {

        #region Inspector Variables
        [SerializeField] private Transform _Player;
        [SerializeField] private ZombieStats _ZombieStats;
        [SerializeField] private Rigidbody _Body;
        #endregion Inspector Variables

        #region Public Variables

        #endregion Public Variables


        #region Unity Methods
        void Start()
        {

        }

        void Update()
        {
            if(!_ZombieStats.IsAlive)
            {
                Death();
                return;
            }
            LookTowards();
            GoTowards();
        }
        #endregion

        #region Private Variables

        #endregion Private Variables

        #region Private Methods

        private void LookTowards()
        {
            if(_Player == null)
            {
                Debug.LogError("Cannot find player");
                return;
            }
            transform.LookAt(_Player, transform.up);
        }

        private void GoTowards()
        {
            if(_Player == null)
            {
                Debug.LogError("Cannot find player");
                return;
            }
            var dir = (_Player.transform.position - transform.position).normalized;
            transform.position += dir * _ZombieStats.Speed * Time.deltaTime;
        }

        private void Death()
        {
            _Body.constraints = RigidbodyConstraints.None;
        }

        #endregion Private Methods
    }
}
