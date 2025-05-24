using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIInteractMark : MonoBehaviour
{
    public static UIInteractMark Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        animator = GetComponent<Animator>();
    }
    private Animator animator;

    public void Show()
    {
        animator.SetTrigger("show");
    }
    public void Exit()
    {
        animator.SetTrigger("exit");
    }
    public void SetLock(bool isLock)
    {
        animator.SetBool("lock", isLock);
    }
}
