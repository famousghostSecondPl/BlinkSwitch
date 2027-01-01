namespace BlinkSwitch
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public sealed class Zombie : MonoBehaviour
    {

        #region Inspector Variables
        [SerializeField] private GameObject _Player;
        [SerializeField] private PathFinding _PathFinding;
        [SerializeField] private ZombieStats _ZombieStats;
        [SerializeField] private Rigidbody _Body;
        [SerializeField] private float _TurnSpeed;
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
        private int _CurrentPathIndex;
        #endregion Private Variables

        #region Private Methods


        public void RotateToward(Vector3 nextPosition)
        {
            Vector3 direction = nextPosition - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            float t = 1f - Mathf.Exp(-_TurnSpeed * Time.deltaTime);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, t);
        }

        private void FollowGeneratedPath(List<PathNode> pathNodes)
        {
            if (pathNodes == null)
            {
                return;
            }
            if (pathNodes.Count > 1)
            {
                RotateToward(pathNodes[1].navNode.position);
                GoTowards(pathNodes[1].navNode.position);
            }
            else
            {
                RotateToward(_Player.transform.position);
                GoTowards(_Player.transform.position);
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
