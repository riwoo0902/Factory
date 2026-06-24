using Script._Modules._FSMModule;
using UnityEngine;

namespace Script._Test
{
    public class IdleMonoState : MonoState
    {
        [SerializeField] private int count;

        public override void OnEnable()
        {
            
        }

        public override void Update()
        {
            count += 1;
        }

        public override void FixedUpdate()
        {
            Debug.Log("Idle");
        }

        public override void OnDisable()
        {
            
        }
        
    }
}