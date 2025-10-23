using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TransitionPanel : MonoBehaviour
{
    public static TransitionPanel Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        animator = GetComponent<Animator>();
    }

    private Animator animator;

    public void ShowTransition(int type)
    {
        animator.SetTrigger("show_" + type);
    }
    public void ExitTransition()
    {
        animator.SetTrigger("exit");
    }
}
