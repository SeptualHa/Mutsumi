using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class FaceTarget : Action
    {
        public SharedTransform Target;
        public override TaskStatus OnUpdate()
        {
            transform.localScale = new Vector3(transform.position.x < Target.Value.position.x ? 1 : -1, 1, 1);
            return TaskStatus.Success;
        }
    }
}
