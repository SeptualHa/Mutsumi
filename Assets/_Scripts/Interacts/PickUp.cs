using GDT;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : Interactable
{
    // 道具
    [SerializeField] private int itemId;
    [SerializeField] private int itemCount;

    public PickUp()
    {
        type = e_InteractableType.PickUp;
        NextState = e_PlayerStateType.Interact;
        OnAnimationRaiseEvent.AddListener(GetItem);
    }

    void GetItem()
    {
        // 判定获得道具
        Debug.Log(">>> Get Item : " + TableManager.tables.TbItem.Get(itemId).Name + " * " + itemCount);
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
        if (PlayerController.Instance.IsAnimationEnd("collectItem"))
        {
            PlayerController.Instance.SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }

}
