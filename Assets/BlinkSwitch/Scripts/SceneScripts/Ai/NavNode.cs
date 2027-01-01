namespace BlinkSwitch
{
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class NavNode
    {
        #region Public Variables
        public List<NavNode> neighbours = new List<NavNode>();
        public int x;
        public int y;
        public int z;
        public Vector3 position;
        public Vector3 size;
        #endregion Public Variables

        #region Public Methods

        public bool CompareNode(NavNode node)
        {
            return x == node.x && y == node.y && z == node.z;
        }

        #endregion Public Methods

        #region Private Variables

        #endregion Private Variables
    }
}
