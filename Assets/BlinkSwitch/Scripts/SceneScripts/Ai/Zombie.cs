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
            FollowGeneratedPath(_PathFinding.ResultPath);
        }

        private void OnDrawGizmos()
        {
            if(_PathFinding == null 
                || _PathFinding.StartNode == null 
                || _PathFinding.TargetNode == null)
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
            var startNavNode = _PathFinding.StartNode.navNode;
            if(startNavNode == null)
            {
                return;
            }
            Gizmos.DrawCube(startNavNode.position, startNavNode.size);

            Gizmos.color = Color.yellow;

            var targetNavNode = _PathFinding.TargetNode.navNode;
            if (targetNavNode == null)
            {
                return;
            }
            Gizmos.DrawCube(targetNavNode.position, targetNavNode.size);

            if(_PathFinding.ResultPath == null || _PathFinding.ResultPath.Count <= 0)
            {
                return;
            }
            Gizmos.color = Color.red;
            foreach (var pathNode in _PathFinding.ResultPath)
            {
                Gizmos.DrawCube(pathNode.navNode.position, pathNode.navNode.size);
            }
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

        private void FollowGeneratedPath(List<PathNode> pathNodes)
        {
            if(GenerateNavMesh.Instance == null)
            {
                return;
            }
            int index = 0;
            while (index < pathNodes.Count)
            {
                GoTowards(pathNodes[index].navNode.position);
                if (GenerateNavMesh.Instance.ObjectIntersection(pathNodes[index].navNode, GetComponent<Collider>()))
                {
                    index++;
                }
            }
        }

        private void GoTowards(Vector3 closestFieldPos)
        {
            if (closestFieldPos == null)
            {
                Debug.LogError("Cannot find closestField");
                return;
            }
            var dir = (closestFieldPos - transform.position).normalized;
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
