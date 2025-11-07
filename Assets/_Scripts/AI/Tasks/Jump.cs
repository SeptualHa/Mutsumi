using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace CusAI
{
    public class Jump : Action
    {
        protected Rigidbody2D rb;
        protected Animator animator;
        protected PhysicsCheckDown pcDown;


        public float jumpSpeed;
        public float horizontalSpeed;
        public bool useTargetPos;
        public SharedVector2 TargetPos;

        public float buildupTime;
        public float endAnimationPlayDistance;

        public string startAnimationName;
        public string endAnimationName;
        public bool endToIdle = true;
        public bool shakeCameraOnLanding;

        private float buildupTimeCounter;
        private bool hasJumped;
        private bool hasLanded;
        private bool hasGrounded;


        public override void OnAwake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = gameObject.GetComponentInChildren<Animator>();
            pcDown = GetComponent<PhysicsCheckDown>();
        }

        public override void OnStart()
        {
            animator.Play(startAnimationName);
        }

        void StartJump()
        {
            hasJumped = true;

            rb.velocity = new Vector2(GetHorizontalSpeed(), jumpSpeed);
        }

        public override TaskStatus OnUpdate()
        {
            if (hasJumped)
            {
                pcDown.CheckDown();
                if (rb.velocity.y <= 0)
                {
                    if (!hasLanded && pcDown.DistanceFromGround < endAnimationPlayDistance)
                    {
                        animator.Play(endAnimationName);
                        hasLanded = true;
                    }
                    if (!hasGrounded && pcDown.IsOnGround)
                    {
                        hasGrounded = true;
                        rb.velocity = Vector2.zero;
                        if (shakeCameraOnLanding)
                        {
                            Debug.Log($"{gameObject.name} : Jump > shake camera on landing");
                        }
                    }
                }
            }

            if (!hasJumped && SharedTool.CustomTimer(ref buildupTimeCounter, buildupTime)) StartJump();
            return SharedTool.IsAnimationEnd(animator, endAnimationName) ? TaskStatus.Success : TaskStatus.Running;
        }

        public override void OnEnd()
        {
            buildupTimeCounter = 0;
            hasJumped = false;
            hasLanded = false;
            hasGrounded = false;

            if (endToIdle) animator.SetTrigger("Idle");
        }

        float GetHorizontalSpeed()
        {
            if (useTargetPos)
            {
                float g = rb.gravityScale * 9.81f;
                float t1 = jumpSpeed / g;
                float h1 = g * t1 * t1 / 2;
                //float h1 = g * t1 / 2 + jumpSpeed * t1;
                float h2 = transform.position.y + h1 - TargetPos.Value.y;
                if(h2 <= 0)
                {
                    return transform.localScale.x * horizontalSpeed;
                }
                float t2 = Mathf.Sqrt(2 * h2 / g);
                float x = TargetPos.Value.x - transform.position.x;
                float speedX = x / (t1 + t2);
                //Debug.Log($"g = {g}, h1 = {h1}, h2 = {h2}, t1 = {t1}, t2 = {t2}, x = {x}, horizontalSpeed = {speedX}");
                return speedX;
            }
            else
            {
                return transform.localScale.x * horizontalSpeed;
            }
        }
    }
}