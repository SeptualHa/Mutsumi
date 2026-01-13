using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchCamera : MonoBehaviour
{
    [Tooltip("默认使用OnTriggerExit()")]
    public bool useTriggerEnter;
    public bool isVertical;
    [SerializeField] private bool isLorU;

    [Space]
    [Header("切换相机border")]
    public bool switchBorder;
    public int col_LorU;
    public int col_RorD;

    [Space]
    [Header("切换相机跟随")]
    public bool switchFollow;
    public int follow_LorU;
    public int follow_RorD;

    void Start()
    { }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!useTriggerEnter) return;

        isLorU = isVertical ? other.transform.position.y > transform.position.y : other.transform.position.x < transform.position.x;
        isLorU = !isLorU;
        CheckSwitchBorder();
        CheckSwitchFollow();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (useTriggerEnter) return;

        isLorU = isVertical ? other.transform.position.y > transform.position.y : other.transform.position.x < transform.position.x;
        CheckSwitchBorder();
        CheckSwitchFollow();
    }

    void CheckSwitchBorder()
    {
        if (!switchBorder) return;

        int index = isLorU ? col_LorU : col_RorD;
        if(index == 999) return;

        ThisScene.Instance.SetCameraBorder(index);
    }
    void CheckSwitchFollow()
    {
        if (!switchFollow) return;

        int index = isLorU ? follow_LorU : follow_RorD;
        if (index == 999) return;

        ThisScene.Instance.SetCameraFollow(index);

    }
}
