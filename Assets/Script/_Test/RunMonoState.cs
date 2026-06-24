using Script._Modules._FSMModule;
using UnityEngine;

namespace Script._Test
{
    public class RunMonoState : MonoState
    {
        

        public override void OnEnable()
        {
            
        }

        public override void Update()
        {
            Debug.Log("Run");
        }

        public override void FixedUpdate()
        {
            
        }

        public override void OnDisable()
        {
            
        }
        
        
    }
}