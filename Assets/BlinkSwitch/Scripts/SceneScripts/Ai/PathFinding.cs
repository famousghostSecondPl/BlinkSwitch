namespace BlinkSwitch
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;


    public sealed class PathFinding : MonoBehaviour
    {
        #region Inspector Variables

        #endregion Inspector Variables

        #region Public Methods
        public List<NavNode> OpenList = new List<NavNode>();
        public HashSet<NavNode> ClosedList = new HashSet<NavNode>();
        public List<NavNode> ResultPath = new List<NavNode>();

        //TOOD: remove this temporary debug things
        public NavNode StartNode;
        public NavNode TargetNode;

        public bool UpdatePath(Transform closestPlayer)
        {
            if (!CalculateStartEndTargetNode(closestPlayer))
            {
                Debug.LogError("Cannot find start node and target node");
                return false;
            }

            // Reset search data for this pathfinding request.
            OpenList.Clear();
            ClosedList.Clear();
            ResultPath.Clear();

            OpenList.Add(new NavNode(StartNode));
            NavNode startPathNode = OpenList[0];
            startPathNode.gCost = 0;
            startPathNode.hCost = Vector3.Distance(StartNode.position, TargetNode.position);
            startPathNode.parent = null;

            while (OpenList.Count > 0)
            {
                NavNode currentNode = OpenList[0];
                foreach (var node in OpenList)
                {
                    if(currentNode.CompareNode(node))
                    {
                        continue;
                    }
                    //compare fcost and if it's equal then compare hcost
                    if(currentNode.fCost > node.fCost || 
                        (Mathf.Approximately(node.fCost, currentNode.fCost) &&  currentNode.hCost > node.hCost))
                    {
                        currentNode = node;
                    }
                }

                if(currentNode.CompareNode(TargetNode))
                {
                    return ReconstructPath(currentNode);
                }

                OpenList.Remove(currentNode);
                ClosedList.Add(currentNode);

                foreach (var neighbour in currentNode.neighbours)
                {
                    if(ClosedList.Contains(neighbour))
                    {
                        continue;
                    }

                    if (OpenList.Contains(neighbour))
                    {
                        float tentativeGCost = currentNode.gCost + Vector3.Distance(currentNode.position, neighbour.position);

                        if (tentativeGCost < neighbour.gCost)
                        {
                            neighbour.gCost = tentativeGCost;
                            neighbour.hCost = Vector3.Distance(neighbour.position, TargetNode.position);
                            neighbour.parent = currentNode;
                        }
                    }
                    else
                    {
                        neighbour.gCost =
                            Vector3.Distance(currentNode.position, neighbour.position) + currentNode.gCost;
                        neighbour.hCost = Vector3.Distance(neighbour.position, TargetNode.position);
                        neighbour.parent = currentNode;
                        OpenList.Add(new NavNode(neighbour));
                    }
                }

            }

            // OpenList is empty: no path exists.
            return false;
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

        private bool ReconstructPath(NavNode node)
        {
            ResultPath.Clear();
            while(node != null)
            {
                ResultPath.Add(node);
                node = node.parent;
            }
            ResultPath.Reverse();
            return true;
        }

        private bool CalculateStartEndTargetNode(Transform closesPlayer)
        {
            int currentStartNodeId = FindClosestNode(transform.position);
            int currentTargetNodeId = FindClosestNode(closesPlayer.position);
            if (currentStartNodeId == -1 || currentTargetNodeId == -1)
            {
                return false;
            }
            if (GenerateNavMesh.Instance == null)
            {
                Debug.LogError("Cannot update path, because nav mesh does not exists");
                return false;
            }

            var navNodes = GenerateNavMesh.Instance.NavNodes;
            if (navNodes == null || navNodes.Count <= 0)
            {
                Debug.LogError("Cannot update path, because nav nodes are not spawned");
                return false;
            }
            if (currentStartNodeId < 0 || currentStartNodeId >= navNodes.Count
                || currentTargetNodeId < 0 || currentTargetNodeId >= navNodes.Count)
            {
                Debug.LogError("Wrong start or target node index");
                return false;
            }
            StartNode = navNodes[currentStartNodeId];
            TargetNode = navNodes[currentTargetNodeId];
            return true;

        }
        #endregion Private Methods
    }
}
