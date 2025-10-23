using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsCheckDown : MonoBehaviour
{
    [Header("检测参数")]
    [SerializeField] private Transform[] checkDownPoints = new Transform[3];
    [SerializeField] private float _checkGroundDistance = 0.15f;
    [SerializeField] private float[] checkDownDistances = new float[3] { 114f, 114f, 114f }; /* 测试用 */

    [Range(1f,20f)]
    [SerializeField] private float maxCheckGroundDistance =1f;

    [Space]
    [Header("检测结果")]
    public float DistanceFromGround;
    public bool IsOnGround;
    public bool IsOnPlatform;
    public Collider2D CurrentPlatform;


    public void CheckDown()
    {
        if (!checkDownPoints[0]) return;

        IsOnGround = false;
        IsOnPlatform = true;

        for (int i = 0; i < checkDownPoints.Length; i++)
        {
            if (!checkDownPoints[i])
            {
                continue;
            }
            RaycastHit2D ray = Physics2D.Raycast(checkDownPoints[i].position, Vector2.down, maxCheckGroundDistance, 1 << 6 | 1 << 7 | 1 << 23);

            checkDownDistances[i] = ray ? ray.distance : 114f; //

            if (!ray) continue;

            if (!IsOnGround && ray.distance < _checkGroundDistance)
            {
                IsOnGround = true;
            }

            if (ray.collider.gameObject.layer == 7)
            {
                CurrentPlatform = ray.collider;
            }
            else if (IsOnPlatform)
            {
                IsOnPlatform = false;
            }
        }

        if (CurrentPlatform && !IsOnPlatform)
        {
            CurrentPlatform = null;
        }

        DistanceFromGround = Mathf.Min(checkDownDistances);

        /*if (!IsOnGround)
        {
            float min = 10f;
            foreach (var dis in checkDownDistances)
            {
                min = dis < min && dis > 0 ? dis : min;
            }

            Debug.Log(">>> " + min);
        }*/
    }
}
