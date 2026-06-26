using Script._Core._EventSystem;

namespace Script._Map._GameMap
{
    public struct MapMakeCompleteEvent : IEvent
    {
        
    }
    public struct MapMakingDataEvent : IEvent
    {
        public float Value { get; private set; }

        public MapMakingDataEvent(float value)
        {
            Value = value; 
        }
    }
}