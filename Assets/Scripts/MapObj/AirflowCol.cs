using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirflowCol : MonoBehaviour
{
    private Rigidbody2D rb;
    private Follow follow;

    public Vector2 colVelocity;
    [SerializeField] private float smooth = 0.5f;
    [SerializeField] private float startTime = 0.5f;
    [SerializeField] private float startTimeCounter;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        follow = GetComponent<Follow>();
        InactivateCol();
    }

    private void OnEnable()
    {
        startTimeCounter = 0;
    }

    void FixedUpdate()
    {
        if (startTimeCounter < startTime)
        {
            startTimeCounter += Time.fixedDeltaTime;
            rb.velocity = Vector2.Lerp(rb.velocity, colVelocity, smooth);
        }
        else
        {
            rb.velocity = colVelocity;
        }
    }

    public void ActivateCol(Vector2 velocity)
    {
        if (velocity.x > 0)
        {
            follow.SetTarget(PlayerController.Instance.LeftPoint);
        }
        else if (velocity.x < 0)
        {
            follow.SetTarget(PlayerController.Instance.RightPoint);
        }
        else if (velocity.y > 0)
        {
            follow.SetTarget(PlayerController.Instance.BottomPoint);
        }
        else if (velocity.y < 0)
        {
            follow.SetTarget(PlayerController.Instance.TopPoint);
        }
        colVelocity = velocity;

        gameObject.SetActive(true);
    }

    public void InactivateCol()
    {
        gameObject.SetActive(false);
    }

}
