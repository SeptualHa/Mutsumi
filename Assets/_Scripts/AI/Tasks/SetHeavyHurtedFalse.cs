using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class SetHeavyHurtedFalse : Action
    {
        public Hurt hurt;

        public override TaskStatus OnUpdate()
        {
            hurt.IsHeavyHurted = false;
            return TaskStatus.Success;
        }
    }
}
