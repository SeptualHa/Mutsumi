using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class CucumberPool : BasePool<Cucumber>
{
    public static CucumberPool Instance;
    private void Awake()
    {
        Instance = this;

        Initialize();
    }

    [SerializeField] private Vector2 objSize;
    [SerializeField] private float offsetY;  /* 射线向上检测 */
    [SerializeField] private float rainRadius;
    [SerializeField] private float getInterval;
    private float getCounter;

    /*
    [Header("Test")]
    [HideInInspector]public float drawInterval;
    [HideInInspector]public List<float> distances;
    [Range(0, 360)]
    public float angle;
    public float offsetX;
    */

    private void Update()
    {
        getCounter += Time.deltaTime;
        if (getCounter > getInterval)
        {
            getCounter = 0;

            /* 需要更准确的检测 to do */
            Get();
        }
        //DrawCheckUp((Vector2)PlayerController.Instance.transform.position + Vector2.right * offsetX + Vector2.up * 0.5f, angle);
    }

    protected override void OnGetPoolObj(Cucumber obj)
    {
        /* 恢复状态 */
        obj.ResetState();
        /* 随机 rotation / color */
        float s = Random.value * 20;
        float v = 100 - Random.value * 30;
        obj.SetRandomRotAndColor(Color.HSVToRGB(117f / 360, s / 100, v / 100), Quaternion.Euler(0, 0, Random.Range(0, 360)));
        //obj.transform.position = CheckUp((Vector2)PlayerController.Instance.transform.position + Vector2.right * Random.Range(-rainRadius, rainRadius) + Vector2.up * 0.5f, obj.transform.eulerAngles.z);
        Vector2 pos = GetRandomCreatePoint((Vector2)PlayerController.Instance.transform.position + Vector2.up * 0.5f, obj.transform.eulerAngles.z);
        if (pos.Equals(Vector2.zero))
        {
            Release(obj);
            return;
        }
        obj.transform.position = pos;
        base.OnGetPoolObj(obj);
    }

    protected override void OnReleasePoolObj(Cucumber obj)
    {
        //obj.Break();
        //obj.LogLiveCounter();
        base.OnReleasePoolObj(obj);
    }

    Vector2 GetRandomCreatePoint(Vector2 origin, float angle)
    {
        float randomX, y;
        float edgeLeft = -0.1f, efgeRight = 0.1f;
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
            efgeRight = hitRight ? hitRight.distance : rainRadius;

        }

        randomX = Random.Range(edgeLeft, efgeRight);
        RaycastHit2D hitUp = Physics2D.BoxCast(origin + Vector2.right * randomX, objSize, angle, Vector2.up, offsetY, 1 << 6);
        y = hitUp ? hitUp.distance : offsetY;
        //Debug.Log($"edgeLeft = {edgeLeft}, efgeRight = {efgeRight}, randomX = {randomX}, y = {y}");

        if (Mathf.Abs(randomX) < 0.3f && y < 1f)
        {
            randomX = Random.Range(edgeLeft, efgeRight);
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



    /* tilemap 使用 composite outline collider ,会作为一个整体被检测到，即 hits.Length 常常只为 0 或 1
     * 进入或离开 composite outline collider 都会被检测，会使 obj 生成在碰撞体内部 */
    Vector2 CheckUp(Vector2 origin, float angle)
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, objSize, angle, Vector2.up, offsetY, 1 << 6);

        if (hits.Length == 0) return origin + Vector2.up * offsetY;
        //Debug.Log($"hits.count = {hits.Length}");
        for (int i = 0; i < hits.Length; i++)
        {
            //Debug.Log("has hit");
            if (hits[i].distance < 0.1f) continue;

            RaycastHit2D hitBack = Physics2D.Raycast(hits[i].point, Vector2.down, 0.1f, 1 << 6);
            if (hitBack.collider) continue;

            //Debug.Log($"hits[i].point = {hits[i].point}");
            //Debug.Log($"new hits[i].point = {origin + Vector2.up * hits[i].distance}");
            return origin + Vector2.up * hits[i].distance;
        }

        return (Vector2)PlayerController.Instance.transform.position + Vector2.up * 0.5f;
    }

    /*
    void DrawCheckUp(Vector2 origin, float angle)
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, objSize, angle, Vector2.up, offsetY, 1 << 6);
        Debug.DrawRay(origin, Vector2.up * offsetY, Color.magenta);
        distances.Clear();
        for (int i = 0; i < hits.Length; i++)
        {
            Debug.DrawLine(origin + Vector2.right * drawInterval * (i + 1), hits[i].point);
            distances.Add(hits[i].distance);
        }
    }
    */
}
