using System;
using System.Collections.Generic;
using Script._Core._ServiceLocator;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Script._Map._GridMap
{
    public interface IGridMap
    {
        Vector3Int GetGridPos(Vector3 position);
        void SetGrid(Vector3Int cellPos, bool value);
        bool CheckGrid(Vector3Int cellPos);
    }
    
    [RequireComponent(typeof(Grid))]
    public class GridMap : MonoBehaviour ,IGridMap
    {
        private Dictionary<Vector3Int, bool> _gridDic = new();
        
        private Grid _grid;

        private void Awake()
        {
            ServiceLocator.Register<IGridMap>(this);
            
            _grid = GetComponent<Grid>();
            
        }
        
        private void OnDestroy()
        {
            ServiceLocator.Register<IGridMap>(new GridMapNullService());
        }

        public Vector3Int GetGridPos(Vector3 position) => _grid.WorldToCell(position);
        public void SetGrid(Vector3Int cellPos, bool value) => _gridDic[cellPos] = value;
        public bool CheckGrid(Vector3Int cellPos) => _gridDic.GetValueOrDefault(cellPos, true);
        
    }
}