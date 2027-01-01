namespace BlinkSwitch
{
    using UnityEngine;

    public sealed class NavNode
    {
        #region Public Variables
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
    }
}
