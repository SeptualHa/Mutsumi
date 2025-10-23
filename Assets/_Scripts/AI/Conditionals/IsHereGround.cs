using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class IsHereGround : Conditional
    {
        public Vector2 startOffset;
        public Vector2 direction;
        public float distance;
        public SharedFloat ResultDistance;

        public override void OnStart()
        {
            ResultDistance = 999;
        }

        public override TaskStatus OnUpdate()
        {

            return CheckGround() ? TaskStatus.Success : TaskStatus.Failure;
        }

        bool CheckGround()
        {
            float isRight = transform.localScale.x > 0 ? 1 : -1;
            Vector2 start = transform.position;
            start += Vector2.right * startOffset.x * isRight + Vector2.up * startOffset.y;
            RaycastHit2D hit = Physics2D.Raycast(start, new Vector2(direction.x * isRight, direction.y), distance + 1f, 1 << 6);
            if (!hit)
            {
                return false;
            }
            else
            {
                ResultDistance = hit.distance;
                return hit.distance <= distance;
            }
        }
    }
}