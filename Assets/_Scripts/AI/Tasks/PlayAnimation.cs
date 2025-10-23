using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class PlayAnimation : Action
    {
        public Animator animator;
        public string animationName;
        public int layer;
        public override TaskStatus OnUpdate()
        {
            animator.Play(animationName,layer,0);
            return TaskStatus.Success;
        }
    }
}
