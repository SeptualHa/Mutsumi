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
        cg = GetComponent<CanvasGroup>();
    }
    private CanvasGroup cg;
    private Animator animator;
    private int playAnim; // 0-不执行 | 1- show | 2-exit
    public TMP_Text text;
    [SerializeField] private bool needShow; // e_InteractableType决定是否显示
    [SerializeField] private bool interacting; // 在交互状态中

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

        CheckShow(type);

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

    void CheckShow(e_InteractableType type)
    {
        if (interacting) return;

        if (type.Equals(e_InteractableType.DoNotShow))
        {
            cg.alpha = 0;
            needShow = false;
        }
        else
        {
            cg.alpha = 1;
            needShow = true;
        }
    }
    public void HideEnterInteract()
    {
        cg.alpha = 0;
        interacting = true;
    }
    public void ShowExitInteract()
    {
        if (needShow)
        {
            cg.alpha = 1;
        }
        interacting = false;
    }
}
