using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class IsExecutedCollapsed : Conditional
    {
        public Hurt hurt;

        public override TaskStatus OnUpdate()
        {
            if (hurt.IsExecutedCollapsed)
            {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}
