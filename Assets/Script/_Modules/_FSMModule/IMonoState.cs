using Script._Core.ModuleSystem;

namespace Script._Modules._FSMModule
{
    public interface IMonoState
    {
        void Init(ModuleOwner owner);
        void Enter();
        void StateUpdate();
        void StateFixedUpdate();
        void Exit() ;
    }
}