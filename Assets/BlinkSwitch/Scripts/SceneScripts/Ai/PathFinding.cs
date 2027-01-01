namespace BlinkSwitch
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [Serializable]
    public class PathNode
    {
        public NavNode navNode;
        public float fCost;
        public float gCost;
        public float hCost;
        public PathNode parent;

        public void AddNavNode(NavNode _navNode)
        {
            navNode = _navNode;
        }

        public void CalculateFCost()
        {
            fCost = gCost + hCost;
        }

        public void SetGCost(float _gCost)
        {
            gCost = _gCost;
        }

        public void SetHCost(float _hCost)
        {
            hCost = _hCost;
        }
    }

    public sealed class PathFinding : MonoBehaviour
    {
        #region Inspector Variables

        #endregion Inspector Variables

        #region Public Methods
        public List<PathNode> OpenList;
        public List<PathNode> CloseList;

        //TOOD: remove this temporary debug things
        public int CurrentStartNodeIndex;
        public int CurrentTargetNodeIndex;

        public void UpdatePath(Transform closestPlayerPos)
        {

            int currentStartNode = FindClosestNode(transform.position);
            int currentTargetNode = FindClosestNode(closestPlayerPos.position);
            if (currentStartNode != -1 && currentTargetNode != -1)
            {
                CurrentStartNodeIndex = currentStartNode;
                CurrentTargetNodeIndex = currentTargetNode;
            }
        }
        #endregion Public Methods

        #region Unity Methods


        #endregion Unity Methods

        #region Private Methods

        private int FindClosestNode(Vector3 pos)
        {
            var navNodes = GenerateNavMesh.Instance.NavNodes;
            if(navNodes == null)
            {
                Debug.Log("Cannot find path, because nav mesh does not exists");
                return -1;
            }
            float distance = 10000000.0f;
            int currentIndex = -1;
            for(int i = 0; i < navNodes.Count; ++i)
            {
                var tmpDist = Vector3.Distance(navNodes[i].position, pos);
                if (distance > tmpDist)
                {
                    distance = tmpDist;
                    currentIndex = i;
                }
            }
            return currentIndex;
        }
        #endregion Private Methods
    }
}
