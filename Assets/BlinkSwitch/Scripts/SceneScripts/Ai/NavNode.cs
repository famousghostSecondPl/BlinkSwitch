namespace BlinkSwitch
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class NavNode : IComparable<NavNode>
    {
        #region Public Variables
        public List<NavNode> neighbours = new List<NavNode>();
        public int x;
        public int y;
        public int z;
        public Vector3 position;
        public Vector3 size;
        public float gCost;
        public float hCost;
        public float fCost => gCost + hCost;
        public NavNode parent;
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
            gCost = 0.0f;
            hCost = 0.0f;
            parent = null;
        }

        public NavNode(NavNode other)
        {
            neighbours = new List<NavNode>(other.neighbours);
            x = other.x;
            y = other.y;
            z = other.z;
            position = other.position;
            size = other.size;
            gCost = other.gCost;
            hCost = other.hCost;
            parent = other.parent;
        }

        public bool CompareNode(NavNode node)
        {
            return x == node.x && y == node.y && z == node.z;
        }

        public override bool Equals(object obj)
        {
            if (obj is not NavNode other)
                return false;

            return CompareNode(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(x, y, z);
        }

        public int CompareTo(NavNode other)
        {
            if (other == null)
                return 1;

            int comparison = fCost.CompareTo(other.fCost);

            if (comparison != 0)
                return comparison;

            comparison = hCost.CompareTo(other.hCost);

            if (comparison != 0)
                return comparison;

            comparison = x.CompareTo(other.x);

            if (comparison != 0)
                return comparison;

            comparison = y.CompareTo(other.y);

            if (comparison != 0)
                return comparison;

            return z.CompareTo(other.z);
        }

        #endregion Public Methods

        #region Private Variables

        #endregion Private Variables
    }
}
