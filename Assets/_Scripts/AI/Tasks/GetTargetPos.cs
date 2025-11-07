using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class GetTargetPos : Action
    {
        public SharedTransform Target;
        public SharedVector2 TargetPos;
        public Vector2 offset;

        public override TaskStatus OnUpdate()
        {
            bool isTargetRight = Target.Value.position.x > transform.position.x;
            TargetPos.Value = Target.Value.position;
            TargetPos.Value += Vector2.right * offset.x * (isTargetRight ? 1 : -1) + Vector2.up * offset.y;
            //Debug.LogWarning(TargetPos.Value);
            return TaskStatus.Success;
        }
    }
}