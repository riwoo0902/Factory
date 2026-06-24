using System;
using Script._Core._FSM;
using Script._Core.ModuleSystem;
using UnityEngine;

namespace Script._Modules._FSMModule
{
    public interface IMonoFsmModule
    {
        void ChangeState<T>();
    }

    public class MonoFsmModule : MonoBehaviour,IModule, IMonoFsmModule
    { 
        [HideInInspector] 
        public string startStateName;
        
        private StateMachine<Type> _stateMachine;
        
        private ModuleOwner _owner;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            
            _stateMachine = new();
            
            IMonoState[] monoStates = GetComponentsInChildren<IMonoState>();
            foreach (IMonoState monoState in monoStates)
            {
                _stateMachine.AddState(monoState.GetType(),monoState);
            }
        }

        public void AfterInitialize()
        {
            foreach (var monoState in _stateMachine.GetStates())
            {
                if (monoState is IMonoState iMonoState)
                {
                    iMonoState.Init(_owner);
                }
            }
            
            Type startType = Type.GetType(startStateName);
            if(startType != null) ChangeState(startType);
            else Debug.LogWarning("Start state not found: " + startStateName);
        }
        
        public void ChangeState<T>() => ChangeState(typeof(T));
        private void ChangeState(Type type) =>  _stateMachine.ChangeState(type);
        
        private void Update()
        {
            _stateMachine.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.FixedUpdate();
        }
        
    }
}