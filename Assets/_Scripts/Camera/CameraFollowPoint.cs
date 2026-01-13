using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowPoint : MonoBehaviour
{
    public GameObject follow_camera;
    public bool fix_x, fix_y;

    [SerializeField] private bool active;
    private Vector2 originPos;

    private void Awake()
    {
        originPos = transform.position;
        ActivateCamera(false);
    }

    private void Update()
    {
        if (active) CheckFollowPlayer();
    }


    public void Activate()
    {
        if (fix_x && fix_y) return;

        active = true;
        ActivateCamera(true);
        CheckFollowPlayer();
    }

    public void Deactivate()
    {
        active = false;
        ActivateCamera(false);
        //transform.position = originPos;
    }

    void CheckFollowPlayer()
    {
        float x, y;
        x = fix_x ? transform.position.x : PlayerController.Instance.transform.position.x;
        y = fix_y ? transform.position.y : PlayerController.Instance.transform.position.y;
        transform.position = new Vector2(x, y);
    }

    void ActivateCamera(bool activate = true)
    {
        if (follow_camera == null) return;
        follow_camera.SetActive(activate);
    }
}
