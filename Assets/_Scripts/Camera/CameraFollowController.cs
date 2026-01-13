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
    float _offsetX, _offsetY;
    public float Smothing;      //0.05f
    public float MaxSpeedFollow; //-18.0f
    public bool DeathFollow;

    [Space]
    public float look_vertical_smooth;
    private Coroutine coroutine_reset_y;


    private void OnDestroy()
    {
        Instance = null;
    }

    void LateUpdate()
    {
        if (Target == null)
        {
            return;
        }

        //if (Target != PlayerController.Instance.transform) return;

        if (DeathFollow)
        {
            transform.position = GetTargetPosition();
        }


        transform.position = Vector3.Lerp(transform.position, GetTargetPosition(), Smothing);


        /* 玩家下落速度达到最大时强制立即跟随 */
        if (PlayerController.Instance.GetComponent<Rigidbody2D>().velocity.y <= MaxSpeedFollow)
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
            Debug.Log("CameraFollowController > GetTargetPosition() >>> 找不到跟随目标 ");
            return Vector3.zero;
        }

        bool fix_x = false, fix_y = false;
        if (Target.GetComponent<CameraFollowPoint>() != null)
        {
            CameraFollowPoint cfp = Target.GetComponent<CameraFollowPoint>();
            fix_x = cfp.fix_x;
            fix_y = cfp.fix_y;
        }

        return new Vector3(Target.position.x + (fix_x ? 0 : _offsetX * PlayerController.Instance.transform.localScale.x), Target.position.y + (fix_y ? 0 : _offsetY), 0.0f);
    }

    public void LookVertical(float y)
    {
        if (coroutine_reset_y != null)
        {
            StopCoroutine(coroutine_reset_y);
            coroutine_reset_y = null;
        }

        _offsetY = Mathf.Lerp(_offsetY, y, look_vertical_smooth);
    }

    public void ResetOffset()
    {
        _offsetX = TargetOffsetX;
        coroutine_reset_y = StartCoroutine(IEResetOffsetY());
    }
    IEnumerator IEResetOffsetY()
    {
        while (true)
        {
            if (Mathf.Abs(_offsetY - TargetOffsetY) < 0.01f)
            {
                _offsetY = TargetOffsetY;
                break;
            }
            yield return null;
            _offsetY = Mathf.Lerp(_offsetY, TargetOffsetY, look_vertical_smooth);

        }
    }

    public void SetCameraFollow(Transform target, bool death)
    {
        if (target != null)
        {
            Target = target;
            if (target.GetComponent<CameraFollowPoint>() != null)
            {
                target.GetComponent<CameraFollowPoint>().Activate();
            }
            if (death)
            {
                transform.position = GetTargetPosition();
                //CameraController.Instance.SetCameraPos(transform.position);
            }
            //CameraController.Instance.SetDeadZoneWidth();
        }
        else
        {
            ResetCameraFollow(death);
        }
    }
    public void ResetCameraFollow(bool death)
    {
        if (Target != null && Target.GetComponent<CameraFollowPoint>() != null)
        {
            Target.GetComponent<CameraFollowPoint>().Deactivate();
        }
        if (PlayerController.Instance != null)
        {
            Target = PlayerController.Instance.transform;
            if (death) transform.position = GetTargetPosition();
        }
        else
        {
            Debug.LogWarning("ResetCameraFollow > Can not find player.");
        }
    }

}
