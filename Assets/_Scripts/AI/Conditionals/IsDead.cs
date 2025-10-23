using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class IsDead : Conditional
    {
        public Hurt hurt;
        public LifeController lifeController;

        public override TaskStatus OnUpdate()
        {
            if (lifeController.IsDead && !hurt.IsExecutedCollapsed)
            {
                return TaskStatus.Success;
            }
            return TaskStatus.Failure;
        }
    }
}
