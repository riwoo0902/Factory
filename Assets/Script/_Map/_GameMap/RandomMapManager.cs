using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Script._Core._EventSystem;
using UnityEngine;

namespace Script._Map._GameMap
{
    [DefaultExecutionOrder(-10)]
    public class RandomMapManager : MonoBehaviour
    {
        private List<IMapMaker> _mapMakers;
        private void Awake()
        {
            _mapMakers = GetComponentsInChildren<IMapMaker>(true).ToList();
            
            StartCoroutine(UpdateMapMakingData());
            
        }

        private IEnumerator UpdateMapMakingData()
        {
            if(_mapMakers == null || _mapMakers.Count == 0) throw new Exception("MapMakers list is empty");
            
            while (true)
            {
                float sum = _mapMakers.Sum(x => x.GetCompleteData());
                float complete = sum / _mapMakers.Count;
                EventBus<MapMakingDataEvent>.Invoke(new MapMakingDataEvent(complete));
                if (_mapMakers.All(x => x.GetComplete())) break;
                yield return null;
            }
            
            EventBus<MapMakeCompleteEvent>.Invoke(new MapMakeCompleteEvent());
        }
        
        
        
    }
}