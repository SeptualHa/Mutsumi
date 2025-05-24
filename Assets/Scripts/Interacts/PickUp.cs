using GDT;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : Interactable
{
    // 道具
    [SerializeField] private int itemId;
    [SerializeField] private int itemCount;
    private bool inAnim;
    // Start is called before the first frame update

    public PickUp()
    {
        NextState = EPlayerStateType.Interact;
        OnAnimationRaiseEvent.AddListener(GetItem);
    }

    public override void DoOnInteract()
    {
        base.DoOnInteract();

        PlayerController.Instance.SetCurrentInteracting(this);
    }

    void GetItem()
    {
        // 判定获得道具
        Debug.Log(">>> Get Item : " + TableManager.Instance.ItemTable.GetData(itemId).Name + " * " + itemCount);
        BagManager.Instance.UpdatePlayerItems(itemId, itemCount, 1);
        /* …… */

        // 物品消失
        gameObject.SetActive(false);
    }

    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetVelocityZero();
        PlayerController.Instance.PlayCollectItemAnimation();  // 播放人物动画

        /* 物品动画 */
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();
    }

    public override bool OnInteractFixedUpdate()
    {
        /*if (!inAnim)
        {
            if (PlayerController.Instance.IsPlayingAnimation("pickup")) inAnim = true;

            return false;
        }
        */
        if (PlayerController.Instance.IsAnimationEnd("collectItem"))
        {
            //GetItem();  // 放到动画事件？
            PlayerController.Instance.SwitchState(EPlayerStateType.Default);
            return true;
        }
        return false;
    }

}
