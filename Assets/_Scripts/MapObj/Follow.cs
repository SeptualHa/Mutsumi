using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform Target;
    [SerializeField] private bool followX;
    [SerializeField] private bool followY;
    public float offsetX;
    public float offsetY;
    [SerializeField] private bool followScaleX;
    [SerializeField] private float smooth;

    private void OnEnable()
    {
        if (Target) transform.position = Target.position;
    }

    void Update()
    {
        if (!followX && !followY) return;
        if (followX && followY)
        {
            MoveToPos(Vector2.right * (Target.position.x + offsetX * (followScaleX ? Target.localScale.x : 1))
                + Vector2.up * (Target.position.y + offsetY));
        }
        else if (followX)
        {
            MoveToPos(Vector2.right * (Target.position.x + offsetX * (followScaleX ? Target.localScale.x : 1)) + Vector2.up * transform.position.y);
        }
        else if (followY)
        {
            MoveToPos(Vector2.right * transform.position.x + Vector2.up * (Target.position.y + offsetY));
        }
    }
    public void SetTarget(Transform point)
    {
        Target = point;
    }

    void MoveToPos(Vector2 pos)
    {
        if (smooth == 0)
        {
            transform.position = pos;
        }
        else
        {
            transform.position = Vector2.Lerp(transform.position, pos, smooth);
        }
    }

}
