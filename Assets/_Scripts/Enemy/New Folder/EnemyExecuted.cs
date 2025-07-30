using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyExecuted : MonoBehaviour
{
    protected LifeController lifeController;
    [SerializeField] protected Hurt hurt;
    [SerializeField] protected ExecuteArea executeAreaCollapsed;

    private void Awake()
    {
        lifeController = GetComponent<LifeController>();
    }

    public void SetExecutedCollapsed(bool executed)
    {
        hurt.IsExecutedCollapsed = executed;
    }
    public void SetExecuteCollapsedActive(bool active)
    {
        executeAreaCollapsed.gameObject.SetActive(active);
    }
    public void SetExecuteCollapsedActiveInAnimation()
    {
        executeAreaCollapsed.gameObject.SetActive(true);
    }

    void Anim_GetExecutedDamage_1()
    {
        lifeController.GetDamageByExecute(EquipWeapon.Instance.GetExecutedDamage_1());
    }
    void Anim_GetExecutedDamage_2()
    {
        lifeController.GetDamageByExecute(EquipWeapon.Instance.GetExecutedDamage_2());
    }
}
