using System;
using System.Collections.Generic;
using System.Linq;
using Script._Core.ModuleSystem;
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
        
        private Dictionary<Type,IMonoState> _stateModuleDict;
        
        private IMonoState _currentState;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;

            _stateModuleDict = new();
            
            IMonoState[] states = GetComponentsInChildren<IMonoState>();
            
            foreach (IMonoState stateModule in states)
            {
                if (!_stateModuleDict.TryAdd(stateModule.GetType(), stateModule))
                {
                    Debug.LogWarning("Can't add AbstractStateModule to " + stateModule.GetType().Name);
                }
            }
            
        }

        public void AfterInitialize()
        {
            foreach (IMonoState state in _stateModuleDict.Values)
            {
                state.Init(_owner);
            }
        }

        private void Start()
        {
            _currentState?.Enter();
        }

        private void Update()
        {
            _currentState?.StateUpdate();
        }

        private void FixedUpdate()
        {
            if(_currentState != null) _currentState.StateFixedUpdate();
        }

        public void ChangeState<T>()
        {
            _currentState?.Exit();
            _currentState = GetState<T>();
            _currentState?.Enter();
        }

        private IMonoState GetState<T>()
        {
            Type type =  typeof(T);
            
            if (_stateModuleDict.TryGetValue(type, out IMonoState module))
            { 
                return module;
            }
            
            IMonoState findState = _stateModuleDict.Values.FirstOrDefault(m => m is T);

            if (findState != null)
            {
                return findState;
            }
            
            Debug.LogWarning($"{type.Name} is not Found");
            
            return null;
        }
        
        
        
        
    }
}