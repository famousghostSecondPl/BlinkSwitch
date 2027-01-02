namespace BlinkSwitch
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;


    struct AABB
    {
        public AABB(Vector3 _minVec, Vector3 _maxVec)
        {
            minVec = _minVec;
            maxVec = _maxVec;
        }
        public Vector3 minVec;
        public Vector3 maxVec;
    }

    public sealed class GenerateNavMesh : MonoBehaviour
    {
        #region Inspector Variables
        [SerializeField] private float _MeshAccuracy;
        [SerializeField] private int _NodeIndex;
        #endregion Inspector Variables

        #region Public Variables
        public static GenerateNavMesh Instance;
        public List<NavNode> NavNodes;
        public NavNode[,,] NavNodesGrid;
        public float MeshAccuracy => _MeshAccuracy;
        #endregion Public Variables

        #region Unity Methods
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            GenerateNodes();
        }

        private void OnValidate()
        {
            if(NavNodes != null)
            {
                CleanNodes();
                GenerateNodes();
            }
        }

        private void OnDrawGizmos()
        {
            //In order to draw debug elements uncommment this method
            //return;
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position, transform.localScale);
            if (NavNodes == null)
            {
                return;
            }
            for (int i = 0; i < NavNodes.Count; ++i)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(NavNodes[i].position, NavNodes[i].size);
            }
            Gizmos.color = Color.green;

            if(_NodeIndex < 0 || _NodeIndex >= NavNodes.Count)
            {
                return;
            }
            foreach(var neighbour in NavNodes[_NodeIndex].neighbours)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawCube(neighbour.position, neighbour.size);
            }
        }

        #endregion Unity Methods

        #region Private Variables
        [System.Obsolete]
        private void GenerateNodes()
        {
            Vector3 localSize = transform.localScale;
            var meshAccuracy = (_MeshAccuracy <= 0.0f) ? 1.0f : _MeshAccuracy;
            int xSize = (int)Mathf.Ceil(localSize.x / meshAccuracy);
            int ySize = (int)Mathf.Ceil(localSize.y / meshAccuracy);
            int zSize = (int)Mathf.Ceil(localSize.z / meshAccuracy);
            NavNodes = new List<NavNode>();
            Vector3 StartPos = transform.position;
            int layer = LayerMask.NameToLayer("Floor");

            var floorObjects = FindObjectsByType<GameObject>(
                FindObjectsSortMode.None
            ).Where(obj => obj.layer == layer).ToArray();

            layer = LayerMask.NameToLayer("Obstacle");

            var obstacles = FindObjectsByType<GameObject>(
                FindObjectsSortMode.None
            ).Where(obj => obj.layer == layer).ToArray();
            NavNodesGrid = new NavNode[xSize, ySize, zSize];
            for(int x = 0; x < xSize; ++x)
            {
                for (int y = 0; y < ySize; ++y)
                {
                    for(int z = 0; z < zSize; ++z)
                    {
                        var nodeSize = Vector3.one * meshAccuracy;
                        Vector3 navNodePos = (new Vector3(x, y, z) * meshAccuracy) + StartPos - 0.5f * localSize;
                        var navNode = new NavNode();
                        navNode.position = navNodePos + nodeSize * 0.5f;
                        navNode.size = nodeSize;
                        bool shouldAddNode = false;
                        foreach (var floor in floorObjects)
                        {
                            if (FloorIntersection(navNode, floor.GetComponent<Collider>()))
                            {
                                shouldAddNode = true;
                                break;
                            }
                        }
                        foreach(var obstacle in obstacles)
                        {
                            if(ObstacleIntersection(navNode, obstacle.GetComponent<Collider>()))
                            {
                                shouldAddNode = false;
                                break;
                            }
                        }
                        if (shouldAddNode)
                        {
                            navNode.x = x;
                            navNode.y = y;
                            navNode.z = z;
                            NavNodes.Add(navNode);
                            NavNodesGrid[x, y, z] = navNode;
                        }
                    }
                }
            }
            for(int i = 0; i < NavNodes.Count; ++i)
            {
                CalculateNeighbours(NavNodes[i], xSize, ySize, zSize);
            }
        }

        private void CalculateNeighbours(NavNode currentNode, int xSize, int ySize, int zSize)
        {
            foreach(var dir in _Directions)
            {
                int xIndex = currentNode.x + dir.x;
                int yIndex = currentNode.y + dir.y;
                int zIndex = currentNode.z + dir.z;
                if (xIndex < 0 || xIndex >= xSize ||
                    yIndex < 0 || yIndex >= ySize ||
                    zIndex < 0 || zIndex >= zSize)
                {
                    continue;
                }
                var neighbourNode = NavNodesGrid[xIndex, 
                                                 yIndex, 
                                                 zIndex];

                if(neighbourNode == null)
                {
                    continue;
                }

                currentNode.neighbours.Add(neighbourNode);
            }
        }

        private void CleanNodes()
        {
            if(NavNodes == null)
            {
                return;
            }
            NavNodes.Clear();
        }

        public bool ObjectIntersection(NavNode navNode, Collider obj)
        {
            Vector3 centerA = navNode.position;
            Vector3 halfA = navNode.size * 0.5f;

            Quaternion rotationA = Quaternion.identity;

            if (obj is not BoxCollider box)
                return false;

            Vector3 centerB = box.transform.TransformPoint(box.center);
            Vector3 halfB = Vector3.Scale(
                box.size * 0.5f,
                Abs(box.transform.lossyScale)
            );

            Quaternion rotationB = box.transform.rotation;

            Vector3[] axisA =
            {
        rotationA * Vector3.right,
        rotationA * Vector3.up,
        rotationA * Vector3.forward
        };

        Vector3[] axisB =
        {
            rotationB * Vector3.right,
            rotationB * Vector3.up,
            rotationB * Vector3.forward
        };

            float[] a = { halfA.x, halfA.y, halfA.z };
            float[] b = { halfB.x, halfB.y, halfB.z };

            const float epsilon = 1e-6f;

            float[,] R = new float[3, 3];
            float[,] AbsR = new float[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    R[i, j] = Vector3.Dot(axisA[i], axisB[j]);
                    AbsR[i, j] = Mathf.Abs(R[i, j]) + epsilon;
                }
            }

            Vector3 tWorld = centerB - centerA;

            Vector3 t = new Vector3(
                Vector3.Dot(tWorld, axisA[0]),
                Vector3.Dot(tWorld, axisA[1]),
                Vector3.Dot(tWorld, axisA[2])
            );

            for (int i = 0; i < 3; i++)
            {
                float ra = a[i];
                float rb = b[0] * AbsR[i, 0]
                         + b[1] * AbsR[i, 1]
                         + b[2] * AbsR[i, 2];

                if (Mathf.Abs(t[i]) > ra + rb)
                    return false;
            }

            for (int j = 0; j < 3; j++)
            {
                float ra = a[0] * AbsR[0, j]
                         + a[1] * AbsR[1, j]
                         + a[2] * AbsR[2, j];

                float rb = b[j];

                float projectedDistance = Mathf.Abs(
                    t[0] * R[0, j] +
                    t[1] * R[1, j] +
                    t[2] * R[2, j]
                );

                if (projectedDistance > ra + rb)
                    return false;
            }

            for (int i = 0; i < 3; i++)
            {
                int i1 = (i + 1) % 3;
                int i2 = (i + 2) % 3;

                for (int j = 0; j < 3; j++)
                {
                    int j1 = (j + 1) % 3;
                    int j2 = (j + 2) % 3;

                    float ra = a[i1] * AbsR[i2, j]
                             + a[i2] * AbsR[i1, j];

                    float rb = b[j1] * AbsR[i, j2]
                             + b[j2] * AbsR[i, j1];

                    float projectedDistance = Mathf.Abs(
                        t[i2] * R[i1, j] -
                        t[i1] * R[i2, j]
                    );

                    if (projectedDistance > ra + rb)
                        return false;
                }
            }

            return true;
        }

        private Vector3 Abs(Vector3 v)
        {
            return new Vector3(
                Mathf.Abs(v.x),
                Mathf.Abs(v.y),
                Mathf.Abs(v.z)
            );
        }

        private bool FloorIntersection(NavNode navNode, Collider floor)
        {
            if(floor == null)
            {
                return false;
            }
            return ObjectIntersection(navNode, floor);
        }

        private bool ObstacleIntersection(NavNode navNode, Collider obstacle)
        {
            if(obstacle == null)
            {
                return false;
            }
            return ObjectIntersection(navNode, obstacle);
        }

        private static readonly Vector3Int[] _Directions =
{
    // Face neighbours (6)
    new Vector3Int( 1,  0,  0),
    new Vector3Int(-1,  0,  0),
    new Vector3Int( 0,  1,  0),
    new Vector3Int( 0, -1,  0),
    new Vector3Int( 0,  0,  1),
    new Vector3Int( 0,  0, -1),

    // Edge neighbours (12)
    new Vector3Int( 1,  1,  0),
    new Vector3Int( 1, -1,  0),
    new Vector3Int(-1,  1,  0),
    new Vector3Int(-1, -1,  0),

    new Vector3Int( 1,  0,  1),
    new Vector3Int( 1,  0, -1),
    new Vector3Int(-1,  0,  1),
    new Vector3Int(-1,  0, -1),

    new Vector3Int( 0,  1,  1),
    new Vector3Int( 0,  1, -1),
    new Vector3Int( 0, -1,  1),
    new Vector3Int( 0, -1, -1),

    // Corner neighbours (8)
    new Vector3Int( 1,  1,  1),
    new Vector3Int( 1,  1, -1),
    new Vector3Int( 1, -1,  1),
    new Vector3Int( 1, -1, -1),
    new Vector3Int(-1,  1,  1),
    new Vector3Int(-1,  1, -1),
    new Vector3Int(-1, -1,  1),
    new Vector3Int(-1, -1, -1)
};

        #endregion Private Variables
    }
}