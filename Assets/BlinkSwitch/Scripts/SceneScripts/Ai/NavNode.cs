namespace BlinkSwitch
{
    using System;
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

        public NavNode()
        {
            neighbours.Clear();
            x = 0;
            y = 0;
            z = 0;
            position = Vector3.zero;
            size = Vector3.zero;
        }

        public NavNode(NavNode other)
        {
            neighbours = new List<NavNode>(other.neighbours);
            x = other.x;
            y = other.y;
            z = other.z;
            position = other.position;
            size = other.size;
        }

        public bool CompareNode(NavNode node)
        {
            return x == node.x && y == node.y && z == node.z;
        }

        #endregion Public Methods

        #region Private Variables

        #endregion Private Variables
    }
}
