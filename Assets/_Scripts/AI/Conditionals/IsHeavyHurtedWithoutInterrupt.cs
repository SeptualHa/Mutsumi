using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class IsHeavyHurtedWithoutInterrupt : Conditional
    {
        public Hurt hurt;
        public SharedBool CanHeavyHurtedInterrupt;

        public override TaskStatus OnUpdate()
        {
            if (hurt.IsHeavyHurted && !CanHeavyHurtedInterrupt.Value)
            {
                hurt.IsHeavyHurted = false;

                return TaskStatus.Success;
            }
            else return TaskStatus.Running;
        }
    }
}
