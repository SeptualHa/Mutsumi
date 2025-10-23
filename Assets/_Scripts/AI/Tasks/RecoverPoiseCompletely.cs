using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class RecoverPoiseCompletely : Action
    {
        public Hurt hurt;

        public override TaskStatus OnUpdate()
        {
            hurt.RecoverPoiseFromCollapsed();
            return TaskStatus.Success;
        }
    }
}


