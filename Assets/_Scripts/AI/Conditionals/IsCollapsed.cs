using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class IsCollapsed : Conditional
    {
        public Hurt hurt;

        public override TaskStatus OnUpdate()
        {
            if (hurt.IsCollapsed)
            {
                //Debug.LogWarning("IsCollapsed >>> Success");
                //hurt.IsCollapsed = false;
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}
