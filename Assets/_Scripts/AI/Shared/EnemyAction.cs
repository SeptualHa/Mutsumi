using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class EnemyAction : Action
    {
        protected Rigidbody2D rb;
        protected Animator animator;
        protected Hurt hurt;
    }
}
