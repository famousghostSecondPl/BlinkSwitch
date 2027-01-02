namespace BlinkSwitch
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class PathNode : IComparable<PathNode>
    {
        #region Public Variables

        public NavNode navNode;
        public float gCost;
        public float hCost;
        public float fCost => gCost + hCost;
        public PathNode parent;

        #endregion Public Variables

        #region Public Methods

        public int CompareTo(PathNode other)
        {
            if (other == null)
                return 1;

            int comparison = fCost.CompareTo(other.fCost);

            if (comparison != 0)
                return comparison;

            comparison = hCost.CompareTo(other.hCost);

            if (comparison != 0)
                return comparison;

            comparison = navNode.x.CompareTo(other.navNode.x);

            if (comparison != 0)
                return comparison;

            comparison = navNode.y.CompareTo(other.navNode.y);

            if (comparison != 0)
                return comparison;

            return navNode.z.CompareTo(other.navNode.z);
        }

        #endregion Public Methods
    }


    public sealed class PathFinding : MonoBehaviour
    {
        #region Inspector Variables

            #endregion Inspector Variables

        #region Public Methods
        public SortedSet<PathNode> OpenList = new SortedSet<PathNode>();
        public HashSet<NavNode> ClosedList = new HashSet<NavNode>();
        public List<NavNode> ResultPath = new List<NavNode>();
        private Dictionary<NavNode, PathNode> SearchNodes = new Dictionary<NavNode, PathNode>();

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

            OpenList.Clear();
            ClosedList.Clear();
            SearchNodes.Clear();
            ResultPath.Clear();

            PathNode startPathNode = new PathNode()
            {
                navNode = StartNode,
                gCost = 0.0f,
                hCost = Distance(StartNode.position, TargetNode.position),
                parent = null
            };

            OpenList.Add(startPathNode);
            SearchNodes.Add(StartNode, startPathNode);

            while (OpenList.Count > 0)
            {
                PathNode currentPathNode = OpenList.Min;

                if (currentPathNode.navNode.CompareNode(TargetNode))
                {
                    return ReconstructPath(currentPathNode);
                }

                OpenList.Remove(currentPathNode);
                ClosedList.Add(currentPathNode.navNode);

                foreach (NavNode neighbour in currentPathNode.navNode.neighbours)
                {
                    if (ClosedList.Contains(neighbour))
                        continue;

                    float tentativeGCost =
                        currentPathNode.gCost +
                        Distance(currentPathNode.navNode.position, neighbour.position);

                    if (!SearchNodes.TryGetValue(neighbour, out PathNode neighbourPathNode))
                    {
                        neighbourPathNode = new PathNode()
                        {
                            navNode = neighbour,
                            gCost = float.PositiveInfinity,
                            hCost = Distance(neighbour.position, TargetNode.position)
                        };

                        SearchNodes.Add(neighbour, neighbourPathNode);
                    }

                    if (tentativeGCost < neighbourPathNode.gCost)
                    {
                        // Remove before changing sorting properties.
                        OpenList.Remove(neighbourPathNode);

                        neighbourPathNode.gCost = tentativeGCost;
                        neighbourPathNode.parent = currentPathNode;

                        OpenList.Add(neighbourPathNode);
                    }
                }
            }

            return false;
        }
        #endregion Public Methods

        #region Unity Methods


        #endregion Unity Methods

        #region Private Methods

        private Vector2Int FindClosestNode(Vector3 pos1, Vector3 pos2)
        {
            if (GenerateNavMesh.Instance == null)
            {
                return -Vector2Int.one;
            }
            var navNodes = GenerateNavMesh.Instance.NavNodes;
            if (navNodes == null)
            {
                Debug.Log("Cannot find path, because nav mesh does not exists");
                return -Vector2Int.one;
            }
            float distance1 = float.MaxValue;
            float distance2 = float.MaxValue;
            int startIndex = -1;
            int endIndex = -1;
            for (int i = 0; i < navNodes.Count; ++i)
            {
                var dir1 = navNodes[i].position - pos1;
                var tmpSqrDist1 = Vector3.Dot(dir1, dir1);
                if (distance1 > tmpSqrDist1)
                {
                    distance1 = tmpSqrDist1;
                    startIndex = i;
                }

                var dir2 = navNodes[i].position - pos2;
                var tmpSqrDist2 = Vector3.Dot(dir2, dir2);
                if (distance2 > tmpSqrDist2)
                {
                    distance2 = tmpSqrDist2;
                    endIndex = i;
                }
            }
            return new Vector2Int(startIndex, endIndex);
        }

        private bool ReconstructPath(PathNode node)
        {
            ResultPath.Clear();

            if (node == null)
                return false;

            while (node != null)
            {
                ResultPath.Add(node.navNode);
                node = node.parent;
            }

            ResultPath.Reverse();

            return true;
        }

        private bool CalculateStartEndTargetNode(Transform closesPlayer)
        {
            Vector2Int startAndEndIndex = FindClosestNode(transform.position, closesPlayer.position);
            if (startAndEndIndex.x == -1 || startAndEndIndex.y == -1)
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
            if (startAndEndIndex.x < 0 || startAndEndIndex.x >= navNodes.Count
                || startAndEndIndex.y < 0 || startAndEndIndex.y >= navNodes.Count)
            {
                Debug.LogError("Wrong start or target node index");
                return false;
            }
            StartNode = navNodes[startAndEndIndex.x];
            TargetNode = navNodes[startAndEndIndex.y];
            return true;

        }

        private float Octile3D(Vector3 a, Vector3 b)
        {
            float dx = MathF.Abs(a.x - b.x);
            float dy = MathF.Abs(a.y - b.y);
            float dz = MathF.Abs(a.z - b.z);

            // Sort so dMax >= dMid >= dMin without allocating an array
            float dMax = dx;
            float dMid = dy;
            float dMin = dz;

            if (dMax < dMid) (dMax, dMid) = (dMid, dMax);
            if (dMid < dMin) (dMid, dMin) = (dMin, dMid);
            if (dMax < dMid) (dMax, dMid) = (dMid, dMax);

            const float D1 = 1f;
            const float D2MinusD1 = 0.41421356f; // sqrt(2) - 1
            const float D3MinusD2 = 0.31783725f; // sqrt(3) - sqrt(2)

            return D1 * dMax + D2MinusD1 * dMid + D3MinusD2 * dMin;
        }

        private float Distance(Vector3 a, Vector3 b, bool optimization = true, bool manhattan = false)
        {
            if (manhattan)
            {
                return Mathf.Abs(b.x - a.x) + Mathf.Abs(b.y - a.y) + Mathf.Abs(b.z - a.z);
            }
            if (optimization)
            {
                return Octile3D(a, b);
            }
            return Vector3.Distance(a, b);
        }
        #endregion Private Methods
    }
}
