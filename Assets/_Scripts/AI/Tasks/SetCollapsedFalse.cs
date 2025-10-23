using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class SetCollapsedFalse : Action
    {
        public Hurt hurt;

        public override TaskStatus OnUpdate()
        {
            hurt.IsCollapsed = false;
            return TaskStatus.Success;
        }
    }
}
