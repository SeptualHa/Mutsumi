using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

namespace CusAI
{
    public class RandomFallingBall : Action
    {
        public e_FlyItemType flyItem;
        public bool randomRot;
        public Vector2 objSize;
        public Vector2 centerPos;
        public float offsetY;  /* 射线向上检测 */
        public float rainRadius;
        public float ignoreRadius;

        public float count = 1;
        /*;
        public float interval;
        public float time;
        private float timeCounter;
        */

        public override TaskStatus OnUpdate()
        {
            for (int i = 0; i < count; i++)
            {
                CreateItem();
            }
            return TaskStatus.Success;
        }

        void CreateItem()
        {
            FlyItem obj = GameObject.Instantiate(GameSOManager.Instance.flyItemSO[flyItem], Vector2.zero, randomRot ? Quaternion.Euler(0, 0, Random.Range(0, 360)) : Quaternion.identity);
            Vector2 pos = GetRandomCreatePoint(centerPos, obj.transform.eulerAngles.z);
            if (pos.Equals(Vector2.zero))
            {
                Object.Destroy(obj.gameObject);
            }
            else
            {
                obj.transform.position = pos;
            }

        }

        Vector2 GetRandomCreatePoint(Vector2 origin, float angle)
        {
            float randomX = 0, y;
            float edgeLeft = -0.1f, edgeRight = 0.1f;
            RaycastHit2D rayLeft = Physics2D.Raycast(origin, Vector2.left, rainRadius, 1 << 6);
            if (rayLeft && rayLeft.distance < 0.5f) { /* 不在左边生成 */ }
            else
            {
                RaycastHit2D hitLeft = Physics2D.BoxCast(origin, objSize, angle, Vector2.left, rainRadius, 1 << 6);
                edgeLeft = hitLeft ? -hitLeft.distance : -rainRadius;
            }
            RaycastHit2D rayRight = Physics2D.Raycast(origin, Vector2.right, rainRadius, 1 << 6);
            if (rayRight && rayRight.distance < 0.5f) { /* 不在右边生成 */ }
            else
            {
                RaycastHit2D hitRight = Physics2D.BoxCast(origin, objSize, angle, Vector2.right, rainRadius, 1 << 6);
                edgeRight = hitRight ? hitRight.distance : rainRadius;

            }

            bool left, right;
            left = -edgeLeft > ignoreRadius;
            right = edgeRight > ignoreRadius;

            if (left && right)
            {
                randomX = Random.value < 0.5f ? Random.Range(edgeLeft, -ignoreRadius) : Random.Range(ignoreRadius, edgeRight);
            }
            else if (!left && !right)
            {
                return Vector2.zero;
            }
            else if (left)
            {
                randomX = Random.Range(edgeLeft, -ignoreRadius);
            }
            else if (right)
            {
                randomX = Random.Range(ignoreRadius, edgeRight);
            }


            RaycastHit2D hitUp = Physics2D.BoxCast(origin + Vector2.right * randomX, objSize, angle, Vector2.up, offsetY, 1 << 6);
            y = hitUp ? hitUp.distance : offsetY;
            //Debug.Log($"edgeLeft = {edgeLeft}, efgeRight = {efgeRight}, randomX = {randomX}, y = {y}");

            if (Mathf.Abs(randomX) < 0.3f && y < 1f)
            {
                randomX = Random.Range(edgeLeft, edgeRight);
                hitUp = Physics2D.BoxCast(origin + Vector2.right * randomX, objSize, angle, Vector2.up, offsetY, 1 << 6);
                y = hitUp ? hitUp.distance : offsetY;
                //Debug.Log("2");
                //Debug.Log($"edgeLeft = {edgeLeft}, efgeRight = {efgeRight}, randomX = {randomX}, y = {y}");
                //Debug.Log("2");
                if (Mathf.Abs(randomX) < 0.3f && y < 1f)
                {
                    Debug.Log("false");
                    return Vector2.zero;
                }
            }
            return origin + Vector2.right * randomX + Vector2.up * y;
        }
    }
}
