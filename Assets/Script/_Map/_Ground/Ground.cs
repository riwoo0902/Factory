using System;
using UnityEngine;

namespace Script._Map._Ground
{
    [RequireComponent(typeof(Terrain))]
    public class Ground : MonoBehaviour
    {
        private Terrain _terrain;
        private void Awake()
        {
            _terrain = GetComponent<Terrain>();
            
            
        }
        
        
        
        
    }
}