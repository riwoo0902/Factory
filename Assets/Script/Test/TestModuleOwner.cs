using Script._Core.ModuleSystem;
using Script._Modules._FSMModule;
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
            _fsmModule.ChangeState<RunAbstractMonoState>();
        }
        
        [ContextMenu("Changes Idle")]
        private void ChangeIdle()
        {
            _fsmModule.ChangeState<IdleAbstractMonoState>();
        }

    }
}