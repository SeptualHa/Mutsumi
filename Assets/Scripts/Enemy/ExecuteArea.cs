using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExecuteArea : MonoBehaviour
{
    [SerializeField] private FSM fsm;
    [SerializeField] private GameObject redPoint;
    [SerializeField] private bool isCollapsedExecute;
    [SerializeField] private bool specialAnimation;
    [SerializeField] private string specialAnimationIndex;
    [Space]
    [SerializeField] private Transform playerStartPos;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 角色接触，在处决列表中加入
            PlayerController.Instance.AddExecuteArea(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 角色离开，从处决列表中排除
            PlayerController.Instance.DeleteExecuteArea(this);
        }

    }

    public void SetExecuteActive(bool active)
    {
        redPoint.SetActive(active);
    }
    public Vector2 GetPlayerStartPosition()
    {
        return playerStartPos.position;
    }
    public int GetPlayFaceDirection()
    {
        return playerStartPos.position.x <= redPoint.transform.position.x ? 1 : -1;
    }
    public void SetrExecutedTrue()
    {
        if (isCollapsedExecute) fsm.SetExecutedCollapsed(true);
        else fsm.SetExecutedNormal(true);
    }
}
