using Script._Modules._FSMModule;
using UnityEngine;

namespace Script._Test
{
    public class RunAbstractMonoState : AbstractMonoState
    {
        

        public override void Enter()
        {
            
        }

        public override void StateUpdate()
        {
            
        }

        public override void StateFixedUpdate()
        {
            Debug.Log("Run");
        }

        public override void Exit()
        {
            
        }
        
        
    }
}