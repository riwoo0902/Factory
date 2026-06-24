using Script._Modules._FSMModule;
using UnityEngine;

namespace Script._Test
{
    public class IdleAbstractMonoState : AbstractMonoState
    {
        [SerializeField] private int count;

        public override void Enter()
        {
            
        }

        public override void StateUpdate()
        {
            count += 1;
        }

        public override void StateFixedUpdate()
        {
            Debug.Log("Idle");
        }

        public override void Exit()
        {
            
        }
        
    }
}