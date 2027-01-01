namespace BlinkSwitch
{
    using NUnit.Framework;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using Unity.AI.Navigation.LowLevel;
    using UnityEngine;
    using UnityEngine.Timeline;
    using UnityEngine.UIElements;

    public sealed class Zombie : MonoBehaviour
    {

        #region Inspector Variables
        [SerializeField] private GameObject _Player;
        [SerializeField] private PathFinding _PathFinding;
        [SerializeField] private ZombieStats _ZombieStats;
        [SerializeField] private Rigidbody _Body;
        #endregion Inspector Variables

        #region Public Variables

        #endregion Public Variables


        #region Unity Methods
        void Start()
        {
            StartCoroutine(FindPlayers());
        }

        void Update()
        {
            if(!_ZombieStats.IsAlive)
            {
                Death();
                return;
            }
            if(_PathFinding == null)
            {
                return;
            }
            FindClosestPlayer();
            if(_Player == null)
            {
                return;
            }
            _PathFinding.UpdatePath(_Player.transform);
            LookTowards();
           //GoTowards();
        }

        private void OnDrawGizmos()
        {
            if(_PathFinding == null 
                || _PathFinding.CurrentStartNodeIndex == -1 
                || _PathFinding.CurrentTargetNodeIndex == -1)
            {
                return;
            }
            if(GenerateNavMesh.Instance == null)
            {
                return;
            }
            var navNodes = GenerateNavMesh.Instance.NavNodes;
            if(navNodes == null || navNodes.Count <= 0)
            {
                return;
            }
            Gizmos.color = Color.blue;
            var startNavNode = navNodes[_PathFinding.CurrentStartNodeIndex];
            if(startNavNode == null)
            {
                return;
            }
            Gizmos.DrawCube(startNavNode.position, startNavNode.size);

            Gizmos.color = Color.yellow;

            var targetNavNode = navNodes[_PathFinding.CurrentTargetNodeIndex];
            if (targetNavNode == null)
            {
                return;
            }
            Gizmos.DrawCube(targetNavNode.position, targetNavNode.size);
        }
        #endregion

        #region Private Variables
        private List<GameObject> _Players;
        #endregion Private Variables

        #region Private Methods

        private void LookTowards()
        {
            if(_Player == null)
            {
                Debug.LogError("Cannot find player");
                return;
            }
            transform.LookAt(_Player.transform, transform.up);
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

        private void FindClosestPlayer()
        {
            if (_Players == null || _Players.Count <= 0)
            {
                Debug.Log("Cannot find any player");
                return;
            }
            _Player = _Players[0];
            float distance = Vector3.Distance(_Players[0].transform.position, transform.position);
            foreach(var player in _Players)
            {
                var tmpDist = Vector3.Distance(player.transform.position, transform.position);
                if(distance > tmpDist)
                {
                    distance = tmpDist;
                    _Player = player;
                }
            }
        }

        private IEnumerator FindPlayers()
        {
            yield return new WaitForSeconds(1.0f);
            int layer = LayerMask.NameToLayer("Player");
            _Players = FindObjectsByType<GameObject>(
                           FindObjectsSortMode.None
                           ).Where(obj => obj.layer == layer).ToList();
        }

        #endregion Private Methods
    }
}
