using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class IsHurt : Conditional
    {
        public Hurt hurt;

        public override TaskStatus OnUpdate()
        {
            if (hurt.IsHurt)
            {
                hurt.IsHurt = false;
                return TaskStatus.Success;
            }
            else return TaskStatus.Running;
        }


    }
}