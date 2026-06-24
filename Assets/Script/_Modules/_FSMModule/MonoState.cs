using System;
using Script.Core.ModuleSystem;
using UnityEngine;

namespace Script._Modules._FSMModule
{
    public abstract class MonoState : MonoBehaviour
    {
        protected ModuleOwner Owner;

        public virtual void Init(ModuleOwner owner)
        {
            Owner = owner;
        }

        public abstract void OnEnable();
        public abstract void Update();
        public abstract void FixedUpdate();
        public abstract void OnDisable() ;
        
    }
}