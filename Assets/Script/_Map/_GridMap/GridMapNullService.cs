using System;
using Script._Core._ServiceLocator;
using UnityEngine;

namespace Script._Map._GridMap
{
    public class GridMapNullService : IGridMap
    {
        
        public Vector3Int GetGridPos(Vector3 position) => throw new Exception("GridMap is Null");

        public void SetGrid(Vector3Int cellPos, bool value) => throw new Exception("GridMap is Null");

        public bool CheckGrid(Vector3Int cellPos) => throw new Exception("GridMap is Null");
        
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void InitializeOnLoadMethod()
        {
            ServiceLocator.Register<IGridMap>(new GridMapNullService());
        }
    }
}