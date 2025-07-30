using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowController : MonoBehaviour
{
    public static CameraFollowController Instance;
    private void Awake()
    {
        Instance = this;

    }


    private void Start()
    {
        FindPlayer();
    }


    public void FindPlayer()
    {
        //Debug.Log("CameraFollowController > FindPlayer() >>> 0");

        GameObject obj = GameObject.FindGameObjectWithTag("Player");


        if (obj == null)
        {
            Debug.Log("CameraFollowController > FindPlayer() >> Player do not exist;");
            return;
        }

        Target = obj.transform;

        transform.position = GetTargetPosition();
    }

    public Transform Target;
    public float TargetOffsetX;  //2.0f
    public float TargetOffsetY;  //0.0f
    public float Smothing;      //0.05f
    public float MaxSpeedFollow; //-18.0f
    public bool DeathFollow;


    private void OnDestroy()
    {
        Instance = null;
    }

    void Update()
    {
        if (Target == null)
        {
            return;
        }

        if (DeathFollow)
        {
            transform.position = Target.position;
        }


        transform.position = Vector3.Lerp(transform.position, GetTargetPosition(), Smothing);

        if (Target.GetComponent<Rigidbody2D>().velocity.y <= MaxSpeedFollow)
        {
            DeathFollow = true;
        }
        else
        {
            DeathFollow = false;
        }
    }


    Vector3 GetTargetPosition()
    {
        //Debug.Log("CameraFollowController > GetTargetPosition()");

        if (transform == null)
        {
            Debug.Log("CameraFollowController > GetTargetPosition() >>> transform == null ");
            return Vector3.zero;
        }
        return new Vector3(Target.position.x + TargetOffsetX * Target.localScale.x, Target.position.y + TargetOffsetY, 0.0f);
    }

    public void LookVertical(float x, float y)
    {
        TargetOffsetX = x > 999 ? 2.0f : x;
        TargetOffsetY = y;
    }

    public void ResetOffset()
    {
        TargetOffsetY = 0.0f;
        TargetOffsetX = 2.0f;
    }

}
