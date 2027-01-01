namespace BlinkSwitch
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [Serializable]
    public class PathNode
    {
        public NavNode navNode;
        public float fCost => gCost + hCost;
        public float gCost;
        public float hCost;
        public PathNode parent;

        public void AddNavNode(NavNode _navNode)
        {
            navNode = _navNode;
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
        public List<PathNode> OpenList = new List<PathNode>();
        public HashSet<NavNode> ClosedList = new HashSet<NavNode>();
        public Dictionary<NavNode, PathNode> SearchNodes = new Dictionary<NavNode, PathNode>();
        public List<PathNode> ResultPath = new List<PathNode>();

        //TOOD: remove this temporary debug things
        public PathNode StartNode;
        public PathNode TargetNode;

        public bool UpdatePath(Transform closestPlayer)
        {
            if (!CalculateStartEndTargetNode(closestPlayer))
            {
                Debug.LogError("Cannot find start node and target node");
                return false;
            }

            // Reset search data for this pathfinding request.
            OpenList.Clear();
            SearchNodes.Clear();
            ClosedList.Clear();
            ResultPath.Clear();

            // 1. Initialize starting node.
            PathNode startPathNode = new PathNode()
            {
                navNode = StartNode.navNode,
                gCost = 0.0f,
                hCost = Vector3.Distance(
                    StartNode.navNode.position,
                    TargetNode.navNode.position
                ),
                parent = null
            };

            OpenList.Add(startPathNode);
            SearchNodes.Add(StartNode.navNode, startPathNode);

            // 2. Main A* loop.
            while (OpenList.Count > 0)
            {
                // Find node with the lowest F cost.
                PathNode currentNode = OpenList[0];

                foreach (PathNode node in OpenList)
                {
                    if (node.fCost < currentNode.fCost ||
                        (Mathf.Approximately(node.fCost, currentNode.fCost) &&
                         node.hCost < currentNode.hCost))
                    {
                        currentNode = node;
                    }
                }

                // 3. Check if we reached the destination.
                if (currentNode.navNode.CompareNode(TargetNode.navNode))
                {
                    ReconstructPath(currentNode);
                    return true;
                }

                // 4. Move current node from Open to Closed.
                OpenList.Remove(currentNode);
                ClosedList.Add(currentNode.navNode);

                // 5. Evaluate neighbours.
                foreach (NavNode neighbour in currentNode.navNode.neighbours)
                {
                    if (ClosedList.Contains(neighbour))
                        continue;

                    float movementCost = Vector3.Distance(
                        currentNode.navNode.position,
                        neighbour.position
                    );

                    float newGCost = currentNode.gCost + movementCost;

                    // Get or create search information for this neighbour.
                    if (!SearchNodes.TryGetValue(neighbour, out PathNode neighbourPath))
                    {
                        neighbourPath = new PathNode()
                        {
                            navNode = neighbour,
                            gCost = float.PositiveInfinity
                        };

                        SearchNodes.Add(neighbour, neighbourPath);
                    }

                    // 6. Check whether we found a better route.
                    if (newGCost < neighbourPath.gCost)
                    {
                        neighbourPath.gCost = newGCost;

                        neighbourPath.hCost = Vector3.Distance(
                            neighbour.position,
                            TargetNode.navNode.position
                        );

                        neighbourPath.parent = currentNode;

                        // Only add it if it isn't already waiting for evaluation.
                        if (!OpenList.Contains(neighbourPath))
                        {
                            OpenList.Add(neighbourPath);
                        }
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

        private void ReconstructPath(PathNode target)
        {
            ResultPath.Clear();

            PathNode current = target;

            while (current != null)
            {
                ResultPath.Add(current);
                current = current.parent;
            }

            ResultPath.Reverse();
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
            StartNode = new PathNode();
            TargetNode = new PathNode();
            StartNode.AddNavNode(navNodes[currentStartNodeId]);
            TargetNode.AddNavNode(navNodes[currentTargetNodeId]);
            return true;

        }
        #endregion Private Methods
    }
}
