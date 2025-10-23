using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

namespace CusAI
{
    public class Shoot : Action
    {
        public e_FlyItemType flyItem;
        public Vector2 startPos;

        public override TaskStatus OnUpdate()
        {
            Vector2 pos = transform.position;
            pos = transform.localScale.x > 0 ? pos + startPos : pos + Vector2.left * startPos.x + Vector2.up * startPos.y;
            FlyItem obj = GameObject.Instantiate(GameSOManager.Instance.flyItemSO[flyItem], pos, Quaternion.identity);
            obj.InitFlyItem(transform);
            return TaskStatus.Success;
        }
    }
}
