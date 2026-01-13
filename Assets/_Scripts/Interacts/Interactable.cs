using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public enum e_InteractableType
{
    DoNotShow, PickUp, Check, Touch, Talk, Rest, Enter, Exit
}


public class Interactable : MonoBehaviour
{
    public e_InteractableType type;
    public bool CanInteract = true;  // 该物品是否可被互动，只与物品状态有关
    public bool PressCanInteract = false;  // 按住互动键是否可被互动
    public bool AutoInteract = false;  // 自动产生互动 
    public bool EnterInteracting = true;  // 该物品互动后是否进入一个持续状态
    public bool ResetInteractable = false;  // 互动结束后可以再次互动
    public bool CanOnlyGround = true;  // 角色站在地面上才能互动
    public bool TimeStop = false; // 互动时是否时停
    public bool Invulnerable = false; // 互动时是否无敌
    public e_PlayerStateType NextState = 0;

    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] private Collider2D col;

    [Tooltip("互动瞬间调用")]
    public UnityEvent OnInteract;
    [Tooltip("动画播放期间调用")]
    public UnityEvent OnAnimationRaiseEvent = new UnityEvent();
    [Tooltip("互动结束后调用")]
    public UnityEvent OnInteractEnd;


    protected void OnEnable()
    {
        if (spriteRenderer == null) spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (col == null) col = GetComponent<Collider2D>();

        if (col) col.enabled = CanInteract;

        SetHighLine(false);
        OnInteract.AddListener(DoOnInteract);
    }

    protected void OnDisable()
    {
        SetHighLine(false);
        OnInteract.RemoveListener(DoOnInteract);
    }


    public void TriggerCanInteract(bool canInteract)
    {
        CanInteract = canInteract;
        col.enabled = canInteract;
        if (canInteract)
        {
            Vector2 offset = col.offset;
            col.offset = Vector2.left;
            col.offset = offset;
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!CanInteract) return;


        // 角色接触物品
        if (other.CompareTag("Player"))
        {
            // 自动触发互动
            if (AutoInteract)
            {
                OnInteract.Invoke();

                /* 玩家状态 */
                PlayerController.Instance.ForcedInteract(NextState);
                return;
            }

            // 手动触发互动，在可互动列表中加入
            PlayerController.Instance.AddInteractable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !AutoInteract)
        {
            // 角色离开物品，从可互动列表中排除
            PlayerController.Instance.DeleteInteractable(this);
        }

    }

    public void SetHighLine(bool show = true)
    {
        /*
        if (!GameSOManager.Instance) return;
        spriteRenderer.material = show ? GameSOManager.Instance.interactablSO.highlightMaterial : GameSOManager.Instance.interactablSO.normalMaterial;
        */
    }

    public virtual void DoOnInteract()
    {
        Debug.Log(this.name + " >>> Interact");

        if (EnterInteracting)
        {
            PlayerController.Instance.SetCurrentInteracting(this);
        }
        else
        {
            if (!ResetInteractable)
            {
                TriggerCanInteract(false);
            }
        }
    }

    public virtual void OnInteractEnter()
    {
        TriggerCanInteract(false);
        if (Invulnerable)
        {
            PlayerController.Instance.SetInvulnerable();
        }
    }
    public virtual void OnInteractExit()
    {
        if (ResetInteractable) TriggerCanInteract(true);
        if (Invulnerable)
        {
            PlayerController.Instance.SetInvulnerableFalse();
        }

        OnInteractEnd.Invoke();
    }
    public virtual bool OnInteractFixedUpdate()
    {
        return false;
    }
}
