using Script._Modules._FSMModule;
using Script.Core.ModuleSystem;
using UnityEngine;

namespace Script._Test
{
    public class TestModuleOwner : ModuleOwner
    {
        
        private IMonoFsmModule _fsmModule;
        protected override void Awake()
        {
            base.Awake();
            _fsmModule = GetModule<IMonoFsmModule>();
        }

        [ContextMenu("Changes Run")]
        private void ChangeRun()
        {
            _fsmModule.ChangeState<RunMonoState>();
        }
        
        [ContextMenu("Changes Idle")]
        private void ChangeIdle()
        {
            _fsmModule.ChangeState<IdleMonoState>();
        }

    }
}