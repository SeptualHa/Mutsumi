using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


namespace CusAI
{
    public class IsTargetInCircleArea : Conditional
    {
        public SharedTransform Target;

        public Transform center;
        public float minRadius = 0;
        public float maxRadius = 5;
        public float startAngle = 0;
        public float angleRange = 360;

        public override void OnAwake()
        {
            if (center == null)
            {
                center = transform;
            }
        }

        public override TaskStatus OnUpdate()
        {
            Vector2 relativePos = Target.Value.position - center.position;

            /* 距离 */
            float distance = relativePos.magnitude;
            if (distance < (minRadius < 0 ? 0 : minRadius) || distance > maxRadius)
            {
                /* 不在半径范围内 */
                return TaskStatus.Failure;
            }

            /* 角度 */
            if (transform.localScale.x < 0)
            {
                relativePos = new Vector2(-relativePos.x, relativePos.y);
            }

            float angle = 90f - Mathf.Atan2(relativePos.x, relativePos.y) * 180 / Mathf.PI;
            Debug.Log($"IsTargetInCircleArea > distance = {distance}, angle = {angle}");

            float deltaAngle = GetDeltaAngle(angle, startAngle);
            if (deltaAngle > angleRange)
            {
                if (minRadius < 0 && distance <= -minRadius)
                {
                    angle = (angle + 180) % 360;
                    deltaAngle = GetDeltaAngle(angle, startAngle);
                    if (deltaAngle <= angleRange) return TaskStatus.Success;
                }

                /* 不在角度范围内 */
                else return TaskStatus.Failure;
            }

            return TaskStatus.Success;
        }

        float GetDeltaAngle(float value, float start)
        {
            float deltaAngle = value - start;
            if (deltaAngle < 0)
            {
                deltaAngle = 360 - start + value;
            }
            return deltaAngle;
        }
    }
}