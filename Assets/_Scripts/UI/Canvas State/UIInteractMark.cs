using System.Collections;
using System.Collections.Generic;
using TMPro;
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
    private int playAnim; // 0-²»Ö´ÐÐ | 1- show | 2-exit
    public TMP_Text text;

    private void LateUpdate()
    {
        CheckPlayAnim();
    }

    void CheckPlayAnim()
    {
        switch (playAnim)
        {
            case 0: return;
            case 1: animator.Play("interact_show"); break;
            case 2: animator.Play("interact_exit"); break;
            default: return;
        }
        playAnim = 0;
    }

    public void Show(e_InteractableType type)
    {
        //animator.Play("interact_show");
        text.text = GameSOManager.Instance.interactablSO[type];
        playAnim = 1;
    }
    public void Exit()
    {
        //animator.Play("interact_exit");
        playAnim = 2;
    }
    public void SetLock(bool isLock)
    {
        animator.SetBool("lock", isLock);
    }
}
