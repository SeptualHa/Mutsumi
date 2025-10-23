using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class SetExecutedCollapsedFalse : Action
    {
        public Hurt hurt;

        public override TaskStatus OnUpdate()
        {
            hurt.IsExecutedCollapsed = false;
            return TaskStatus.Success;
        }
    }
}

