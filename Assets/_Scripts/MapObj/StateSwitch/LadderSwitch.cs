using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadderSwitch : StateSwitch
{
    [Header("0：未解锁")]
    [Header("1：已解锁")]
    public Animator animator;

    private void Awake()
    {
        state_count = 2;

        animator = GetComponent<Animator>();

    }

    private void OnEnable()
    {
        /* 测试用，后面删 */
        SetInitialState(1);
    }

    public void SetInitialState(int state)
    {
        currentState = state;

        switch (currentState)
        {
            case 1:
                animator.SetTrigger("unlocked");
                break;
            default: break;
        }
    }

    public override void SwitchState(int index)
    {
        base.SwitchState(index);

        switch (currentState)
        {
            case 1:
                animator.SetTrigger("unlock");
                break;
            default: break;
        }
    }

}
