using System;
using System.Collections.Generic;
using System.Linq;
using Script._Core.ModuleSystem;
using Script.Core.ModuleSystem;
using Unity.VisualScripting;
using UnityEngine;

namespace Script._Modules._FSMModule
{
    public interface IMonoFsmModule
    {
        void ChangeState<T>();
    }

    public class MonoFsmModule : MonoBehaviour,IModule, IMonoFsmModule
    {
        private ModuleOwner _owner;
        
        private Dictionary<Type,MonoState> _stateModuleDict;
        
        [SerializeField]
        private MonoState currentState;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;

            _stateModuleDict = new();
            
            MonoState[] states = GetComponentsInChildren<MonoState>();
            
            foreach (MonoState stateModule in states)
            {
                if (!_stateModuleDict.TryAdd(stateModule.GetType(), stateModule))
                {
                    Debug.LogWarning("Can't add AbstractStateModule to " + stateModule.GetType().Name);
                }
            }
            
        }

        public void AfterInitialize()
        {
            foreach (MonoState state in _stateModuleDict.Values)
            {
                state.gameObject.SetActive(state == currentState);
                state.Init(_owner);
            }
        }

        private void Update()
        {
            if(currentState != null) currentState.Update();
        }

        private void FixedUpdate()
        {
            if(currentState != null) currentState.FixedUpdate();
        }

        public void ChangeState<T>()
        {
            if(currentState != null) currentState.gameObject.SetActive(false);
            currentState = GetState<T>();
            if(currentState != null) currentState.gameObject.SetActive(true);
        }

        private MonoState GetState<T>()
        {
            Type type =  typeof(T);
            
            if (_stateModuleDict.TryGetValue(type, out MonoState module))
            { 
                return module;
            }
            
            MonoState findState = _stateModuleDict.Values.FirstOrDefault(m => m is T);

            if (findState != null)
            {
                return findState;
            }
            
            Debug.LogWarning($"{type.Name} is not Found");
            
            return null;
        }
        
        
        
        
    }
}