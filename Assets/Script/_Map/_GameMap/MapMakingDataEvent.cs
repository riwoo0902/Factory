using Script._Core._EventSystem;
using UnityEngine;

namespace Script._Map._GameMap
{
    public struct MapMakingDataEvent : IEvent
    {
        public float Complete { get; private set; }
        
        public MapMakingDataEvent(float complete)
        {
            Complete = Mathf.Clamp(complete,0,100);
        }
    }
}