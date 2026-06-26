using System.Collections;
using System.Linq;
using LrwLib.ButtonAttribute;
using Script._Core._EventSystem;
using UnityEngine;

namespace Script._Map._GameMap
{
    [DefaultExecutionOrder(-10)]
    public class RandomMapManager : MonoBehaviour
    {
        private IMapMaker[] _mapMakers;
        
        [Button("Make Map")]
        private void Awake()
        {
            _mapMakers = GetComponentsInChildren<IMapMaker>(true);
            
            StartCoroutine(UpdateMapMakingData());
        }

        private IEnumerator UpdateMapMakingData()
        {
            if (_mapMakers == null || _mapMakers.Length == 0)
            {
                Debug.LogWarning("MapMaker is not found");
                yield break;
            }
            
            while (true)
            {
                float sum = _mapMakers.Sum(x => x.GetCompleteData());
                float complete = sum / _mapMakers.Length;
                EventBus<MapMakingDataEvent>.Invoke(new MapMakingDataEvent(complete));
                if (_mapMakers.All(x => x.GetComplete())) break;
                yield return null;
            }
            
            EventBus<MapMakeCompleteEvent>.Invoke(new MapMakeCompleteEvent());
        }
        
        
        
    }
}