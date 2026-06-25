using System;
using System.Collections.Generic;
using UnityEngine;

namespace Script._Core._EventSystem
{
    [CreateAssetMenu(fileName = "Event Channel", menuName = "Core/Event/Event Channel", order = 0)]
    public class EventChannel : ScriptableObject
    {
        private Dictionary<Type, Action<IEvent>> _events = new();

        public void Add<T>(Action<T> action) where T : IEvent
        {
            Type type = typeof(T);
            if (_events.TryGetValue(type, out Action<IEvent> action2))
            {
                //action2 += action;
            }
        }


    }
}