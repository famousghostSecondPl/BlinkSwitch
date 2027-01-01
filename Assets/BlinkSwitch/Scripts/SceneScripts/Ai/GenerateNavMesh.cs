namespace BlinkSwitch
{
    using System.Collections.Generic;
    using Unity.VisualScripting;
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
        [SerializeField] private int _MeshAccuracy;
        #endregion Inspector Variables

        #region Public Variables
        public GenerateNavMesh Instance;
        public List<NavNode> NavNodes;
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
        }

        #endregion Unity Methods

        #region Private Variables
        private void GenerateNodes()
        {
            Vector3 localSize = transform.localScale;
            var meshAccuracy = (_MeshAccuracy <= 0) ? 1 : _MeshAccuracy;
            int xSize = (int)Mathf.Ceil(localSize.x / meshAccuracy);
            int ySize = (int)Mathf.Ceil(localSize.y / meshAccuracy);
            int zSize = (int)Mathf.Ceil(localSize.z / meshAccuracy);
            NavNodes = new List<NavNode>();
            Vector3 StartPos = transform.position;
            var floorObjects = GameObject.FindGameObjectsWithTag("Floor");
            var obstacles = FindObjectsByType<Obstacle>();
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
                            NavNodes.Add(navNode);
                        }
                    }
                }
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

        private bool ObjectIntersection(NavNode navNode, Collider obj)
        {
            AABB navAABB = new AABB(navNode.position - navNode.size * 0.5f, 
                                    navNode.position + navNode.size * 0.5f);

            AABB objAABB = new AABB(obj.bounds.min,
                                    obj.bounds.max);


            bool xCheck = navAABB.maxVec.x > objAABB.minVec.x 
                          && navAABB.minVec.x < objAABB.maxVec.x;
            bool yCheck = navAABB.maxVec.y > objAABB.minVec.y
              && navAABB.minVec.y < objAABB.maxVec.y;
            bool zCheck = navAABB.maxVec.z > objAABB.minVec.z
              && navAABB.minVec.z < objAABB.maxVec.z;

            return xCheck && yCheck && zCheck;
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

        #endregion Private Variables
    }
}