using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class PhysicsCheck : MonoBehaviour
{
    [Header("地面")]
    [SerializeField] private Transform[] checkDownPoints = new Transform[3];
    [SerializeField] private float _checkGroundDistance = 0.15f;
    [SerializeField] private float[] checkDownDistances = new float[3] { 114f, 114f, 114f }; /* 测试用 */

    [Header("斜坡")]
    [SerializeField] private Transform checkSlopePoint1;
    [SerializeField] private Transform checkSlopePoint2;
    private Vector2 slopeNormal1;
    private Vector2 slopeNormal2;
    public Vector2 slopeNormal;
    public Vector2 SlopeDirection;
    [SerializeField] private float _checkSlopeDistance = 0.2f;

    [Header("墙壁")]
    [SerializeField] private Transform checkWallPoint;
    [SerializeField] private float _checkWallDistance = 0.006f;
    [SerializeField] private float checkWallDisance = 114f;

    [Header("头顶")]
    [SerializeField] private Transform checkHeadPoint;
    [SerializeField] private float _checkHeadDistance = 0.5f;

    public bool IsOnGround;
    public bool IsOnSlope;
    public bool IsOnPlatform;
    public Collider2D CurrentPlatform;
    public bool IsOnLeftWall;
    public bool IsOnRightWall;
    public bool IsInTunnel;
    // public Collider2D ForwardHill;

    public bool IsInAirflow;
    public bool IsInWater;
    public bool IsOnElevator;
    public Transform CurrentElevator;
    public UnityEvent OnNewElevator;


    private void FixedUpdate()
    {
        CheckDown();
        CheckSlope();
        CheckWall();
        CheckHead();
    }

    void CheckDown()
    {
        if (!checkDownPoints[0]) return;

        IsOnGround = false;
        IsOnPlatform = true;

        //bool onElevatorFlag = false;

        for (int i = 0; i < checkDownPoints.Length; i++)
        {
            if (!checkDownPoints[i])
            {
                continue;
            }
            RaycastHit2D ray = Physics2D.Raycast(checkDownPoints[i].position, Vector2.down, 1f, 1 << 6 | 1 << 7 | 1 << 23);

            checkDownDistances[i] = ray ? ray.distance : 114f; //

            if (!ray) continue;

            if (ray.distance < _checkGroundDistance)
            {
                IsOnGround = true;

                /* 在电梯上 */
                if (ray.transform.CompareTag("Elevator"))
                {
                    //onElevatorFlag = true;
                    if (!IsOnElevator)
                    {
                        IsOnElevator = true;
                        Transform parent = ray.transform.GetComponent<ElevatorFloor>().elevatorParent;
                        if (CurrentElevator != parent)
                        {
                            CurrentElevator = parent;
                            OnNewElevator.Invoke();
                        }
                    }
                }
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

        if (!IsOnGround)
        {
            IsOnPlatform = false;
        }

        if (CurrentPlatform && !IsOnPlatform)
        {
            CurrentPlatform = null;
        }

        /* 不在电梯上（改为通过离开较大的触发器来离开电梯） */
        /*
        if (!onElevatorFlag && IsOnElevator)
        {
            IsOnElevator = false;
            CurrentElevator = null;
            OnNewElevator.Invoke();
        }
        */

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

    void CheckSlope()
    {
        if (!checkSlopePoint1) return;

        if (!IsOnGround)
        {
            IsOnSlope = false;
            SlopeDirection = Vector2.right;
            return;
        }

        RaycastHit2D ray1 = Physics2D.Raycast(checkSlopePoint1.position, Vector2.down, _checkSlopeDistance, 1 << 6 | 1 << 7 | 1 << 23);
        RaycastHit2D ray2 = Physics2D.Raycast(checkSlopePoint2.position, Vector2.down, _checkSlopeDistance, 1 << 6 | 1 << 7 | 1 << 23);

        slopeNormal1 = ray1 ? ray1.normal : Vector2.up;
        slopeNormal2 = ray2 ? ray2.normal : Vector2.up;
        if (ray1) Debug.DrawRay(ray1.point, slopeNormal1, UnityEngine.Color.red);
        if (ray2) Debug.DrawRay(ray2.point, slopeNormal2, UnityEngine.Color.blue);

        if (ray1 && ray2)
        {
            slopeNormal = ray1.point.y > ray2.point.y ? ray1.normal : ray2.normal;
        }
        else
        {
            slopeNormal = ray1 ? ray1.normal : ray2 ? ray2.normal : Vector2.up;
        }


        if (Mathf.Abs(slopeNormal.x) > 0.1f && Mathf.Abs(slopeNormal.x) < Mathf.Abs(slopeNormal.y) + 0.1f)
        {
            IsOnSlope = true;
            SlopeDirection = -Vector2.Perpendicular(slopeNormal).normalized;
        }
        else
        {
            IsOnSlope = false;
            SlopeDirection = Vector2.right;
        }
    }

    void CheckWall()
    {
        if (!checkWallPoint) return;

        RaycastHit2D hit = Physics2D.Raycast(checkWallPoint.position, Vector2.left * transform.localScale.x, 1.0f, 1 << 8);

        checkWallDisance = hit ? hit.distance : 114f;

        if (hit && hit.distance < _checkWallDistance)
        {
            //IsOnLeftWall = transform.localScale.x > 0 ? true : false;
            //IsOnRightWall = transform.localScale.x < 0 ? true : false;
            IsOnLeftWall = transform.position.x > hit.point.x ? true : false;
            IsOnRightWall = !IsOnLeftWall;
        }
        else
        {
            IsOnLeftWall = false;
            IsOnRightWall = false;
        }
    }

    void CheckHead()
    {
        if (!checkHeadPoint) return;

        if (!IsOnGround)
        {
            IsInTunnel = false;
            return;
        }

        RaycastHit2D hit = Physics2D.Raycast(checkHeadPoint.position, Vector2.up, _checkHeadDistance, 1 << 6);

        if (hit)
        {
            IsInTunnel = true;
        }
        else
        {
            IsInTunnel = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            IsInWater = true;
        }
        /*
        else if (other.CompareTag("Elevator"))
        {
            IsOnElevator = true;
        }
        */
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            IsInWater = false;
        }
        else if (other.CompareTag("Elevator"))
        {
            IsOnElevator = false;
            CurrentElevator = null;
            OnNewElevator.Invoke();
        }
    }

    public void ClearCurrentElevator()
    {
        if (IsOnElevator)
        {
            CurrentElevator = null;
            OnNewElevator.Invoke();
        }
    }

}
