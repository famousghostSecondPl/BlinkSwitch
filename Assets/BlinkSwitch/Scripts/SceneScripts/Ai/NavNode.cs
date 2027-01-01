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
        public NavNode parent;
        public Vector3 position;
        public Vector3 size;
        public float fCost;
        public float gCost;
        public float hCost;
        #endregion Public Variables

        #region Public Methods
        public void CalculateFCost()
        {
            fCost = gCost + hCost;
        }

        public void UpdateHCost(float _gCost)
        {
            gCost = _gCost;
        }

        public void UpdateGCost(float _hCost)
        {
            hCost = _hCost;
        }

        #endregion Public Methods

        #region Private Variables

        #endregion Private Variables
    }
}
