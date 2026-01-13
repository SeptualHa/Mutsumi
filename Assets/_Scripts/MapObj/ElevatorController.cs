using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static UnityEditor.PlayerSettings;

public class ElevatorController : MonoBehaviour
{
    [Header("0：未解锁")]
    [Header("1：已解锁，位置1（默认位置）")]
    [Header("2：已解锁，位置2")]
    [Space]
    [Header("实时状态")]
    public bool isRunning;
    public int targetPoint;
    public int lastPoint;
    [Space]
    [Header("基础信息")]
    public bool unlock;
    public bool auto;
    public bool useSameRouteReturning;
    private bool reverse;
    public float speed;
    public Transform elevator;
    public Transform[] points;
    [Space]
    public float waitTime;
    [Space]
    [Header("非自动运行")]
    public GameObject launch;
    public ElevatorCaller[] callers;
    [Space]
    public UnityEvent OnReach;


    private void Start()
    {
        /* 设置初始位置 */
        elevator.position = points[0].position;
        SetTargetPoint(0);

        Stop();
    }

    private void FixedUpdate()
    {
        if (isRunning)
        {
            GoToTargetPoint();
            CheckReachTarget();
        }
    }

    [ContextMenu("LaunchToNext")]
    public void LaunchToNext()
    {
        StartCoroutine(IERun());

        SetTargetPointNext();

        /* 动画 */

    }
    public void LaunchTo(int index)
    {
        if (index == targetPoint) return;

        Stop();
        StartCoroutine(IERun());

        SetTargetPoint(index);

        /* 动画 */

    }

    [ContextMenu("Return")]
    public void Return()
    {
        Stop();
        StartCoroutine(IERun());

        if (useSameRouteReturning) reverse = !reverse;
        SetTargetPoint(lastPoint);



        /* 动画 */
    }

    void Stop()
    {
        isRunning = false;

        if (auto)
        {
            StartCoroutine(IERun());
        }

    }

    IEnumerator IERun()
    {
        yield return new WaitForSeconds(waitTime);
        Run();
    }

    void Run()
    {
        if (auto) SetTargetPointNext();
        isRunning = true;
    }

    void SetTargetPointNext()
    {
        int index = targetPoint;
        if (!reverse)
        {
            index++;
            if (index >= points.Length)
            {
                if (useSameRouteReturning)
                {
                    index = points.Length - 2;
                    reverse = true;
                }
                else
                {
                    index = 0;
                }
            }
        }
        else
        {
            index--;
            if (index < 0)
            {
                index = 1;
                reverse = false;
            }
        }

        SetTargetPoint(index);
    }

    void GoToTargetPoint()
    {
        elevator.position = Vector3.MoveTowards(elevator.position, points[targetPoint].position, speed * Time.fixedDeltaTime);
    }

    void SetTargetPoint(int index)
    {
        lastPoint = targetPoint;
        targetPoint = index;

        foreach (var caller in callers)
        {
            if (caller.index == index)
            {
                caller.InactivateCaller();
            }
            else
            {
                caller.ActivateCaller();
            }
        }
    }

    void CheckReachTarget()
    {
        if (Vector3.Distance(elevator.position, points[targetPoint].position) < 0.01f)
        {
            Stop();

            if (!auto)
            {
                OnReach.Invoke();
            }
        }
    }


}
