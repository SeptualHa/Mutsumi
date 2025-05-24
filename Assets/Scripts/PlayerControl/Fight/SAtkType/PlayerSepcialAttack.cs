using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSepcialAttack : MonoBehaviour
{
    public bool usableOnGround;
    public bool usableOnAir;
    protected Weapon weapon;
    [Space]
    [SerializeField] protected int currentSAtkStep;
    protected Dictionary<int, ISubState> SAtkStates = new Dictionary<int, ISubState>();
    public bool canReInput;
    public bool canReadReInputs;
    public bool attackOver;

    /* µ÷ÊÔÓÃ */
    //public float step1_time;
    //public float value;


    public bool SwitchState(int stateIndex)
    {
        //Debug.Log("SAtk switch state: " + currentSAtkStep + " -> " + stateIndex);
        if (currentSAtkStep != 0) SAtkStates[currentSAtkStep].OnExit();
        currentSAtkStep = stateIndex;
        if (currentSAtkStep != 0)
        {
            SAtkStates[currentSAtkStep].OnEnter();
            weapon.PlayerSAtkAnimation(currentSAtkStep);
            return false;
        }
        return true;
    }

    public bool OnFixedUpdate()
    {
        return SAtkStates[currentSAtkStep].OnFixedUpdate();
    }

    public void SetAnimatorValue(float value)
    {
        weapon.SetAnimatorValue(value);
    }

    public void SetCanReInputTrue()
    {
        canReInput = true;
    }
    public void SetCanReadReInputsTrue()
    {
        canReadReInputs = true;
    }
    public void SetAttackOverTrue()
    {
        attackOver = true;
    }

}
