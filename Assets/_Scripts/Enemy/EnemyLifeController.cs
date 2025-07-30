using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class EnemyLifeController : LifeController
{
    [Header("UI")]
    [SerializeField] protected UIStateBarController hpController;
    [SerializeField] protected UIStateBarController poiseController;

    private void Start()
    {
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        hpController.InitiateBar(CurrentHp / maxHp);
        poiseController.InitiateBar(1 - currentPoise / maxPoise);
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        poiseController.UpdateRealBar(1 - currentPoise / maxPoise);
    }

    protected override void UpdateHp(float deltaHp)
    {
        base.UpdateHp(deltaHp);

        /* UI */
        hpController.UpdateRealBar(CurrentHp / maxHp);
    }
}
