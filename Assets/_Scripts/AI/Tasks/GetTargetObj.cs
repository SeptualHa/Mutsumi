using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class GetTargetObj : Action
    {
        public SharedTransform Target;

        public override TaskStatus OnUpdate()
        {
            Target.Value = PlayerController.Instance.transform;

            return Target.Value == null ? TaskStatus.Failure : TaskStatus.Success;
        }
    }
}
