using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class CheckDoKnocked : Action
    {
        public Hurt hurt;
        private Rigidbody2D rb;
        private bool doneKnocked;

        public override void OnAwake()
        {
            Debug.Log(">>>>>>> awake");
            rb = GetComponent<Rigidbody2D>();
        }

        public override void OnStart()
        {
            Debug.Log(">>>>>>> start");
            doneKnocked = false;
        }

        public override TaskStatus OnUpdate()
        {
            //if (lifeController.IsDead) return TaskStatus.Running;

            if (hurt.DoKnocked)
            {
                hurt.DoKnocked = false;

                if(!hurt.IsCollapsed)
                {
                    doneKnocked = true;
                    rb.velocity = Vector3.zero;
                    rb.AddForce(hurt.GetKnockForce());
                }
                else
                {
                    hurt.IsKnocked = false;
                }

                hurt.ResetKnockForce();
            }

            if(doneKnocked && !hurt.IsKnocked)
            {
                rb.velocity = Vector3.zero;
                return TaskStatus.Success;
            }

            return TaskStatus.Running;
        }
    }
}
