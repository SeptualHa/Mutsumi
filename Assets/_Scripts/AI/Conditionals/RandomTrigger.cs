using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class RandomTrigger : Conditional
    {
        public float probability;

        public override TaskStatus OnUpdate()
        {
            float result = Random.value;
            return result < probability ? TaskStatus.Success : TaskStatus.Failure;
        }
    }
}