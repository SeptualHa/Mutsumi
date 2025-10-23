using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class DoHurt : Action
    {
        public GameObject objFXController;
        public Animator animator;

        private FXController fXController;

        public override void OnAwake()
        {
            fXController = objFXController.GetComponent<FXController>();
        }
        public override TaskStatus OnUpdate()
        {
            animator.Play("hurt", 1);
            fXController[e_FXType.blood_blue_1].Play();
            return TaskStatus.Success;
        }
    }
}
