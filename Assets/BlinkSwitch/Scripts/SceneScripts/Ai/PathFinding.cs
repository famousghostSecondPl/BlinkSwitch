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

        private Vector3Int WorldToGrid(Vector3 worldPosition)
        {
            Vector3 gridOrigin =
                GenerateNavMesh.Instance.transform.position -
                0.5f * GenerateNavMesh.Instance.transform.localScale;

            float accuracy = GenerateNavMesh.Instance.MeshAccuracy;

            return new Vector3Int(
                Mathf.FloorToInt((worldPosition.x - gridOrigin.x) / accuracy),
                Mathf.FloorToInt((worldPosition.y - gridOrigin.y) / accuracy),
                Mathf.FloorToInt((worldPosition.z - gridOrigin.z) / accuracy)
            );
        }

        private NavNode FindClosestNode(Vector3 worldPosition, int searchRadius = 3)
        {
            if (GenerateNavMesh.Instance == null)
            {
                return null;
            }
            Vector3Int center = WorldToGrid(worldPosition);

            var nodeGrid = GenerateNavMesh.Instance.NavNodesGrid;

            NavNode closestNode = null;
            float closestDistance = float.MaxValue;

            for (int x = -searchRadius; x <= searchRadius; ++x)
            {
                for (int y = -searchRadius; y <= searchRadius; ++y)
                {
                    for (int z = -searchRadius; z <= searchRadius; ++z)
                    {
                        int gridX = center.x + x;
                        int gridY = center.y + y;
                        int gridZ = center.z + z;

                        if (!IsInsideGrid(gridX, gridY, gridZ))
                            continue;

                        NavNode node = nodeGrid[gridX, gridY, gridZ];

                        if (node == null)
                            continue;

                        float distance = (node.position - worldPosition).sqrMagnitude;

                        if (distance < closestDistance)
                        {
                            closestDistance = distance;
                            closestNode = node;
                        }
                    }
                }
            }

            return closestNode;
        }

        private bool IsInsideGrid(int x, int y, int z)
        {
            if (GenerateNavMesh.Instance == null)
            {
                return false;
            }
            var navGrid = GenerateNavMesh.Instance.NavNodesGrid;
            return x >= 0 && x < navGrid.GetLength(0) &&
                   y >= 0 && y < navGrid.GetLength(1) &&
                   z >= 0 && z < navGrid.GetLength(2);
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

        private bool CalculateStartEndTargetNode(Transform closestPlayer)
        {
            StartNode = FindClosestNode(transform.position);
            if(StartNode == null)
            {
                Debug.LogError("Cannot find start node");
                return false;
            }

            TargetNode = FindClosestNode(closestPlayer.position);
            if (TargetNode == null)
            {
                Debug.LogError("Cannot find target node");
                return false;
            }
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
