using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public interface ISubState
{
    void OnEnter();
    void OnExit();
    bool OnFixedUpdate();
}

/* 按住x自动进入下一阶段，松开取消 */
public class SAtkStartState1 : ISubState
{
    PlayerSepcialAttack psa;
    int nextStateIndex;
    float maxValue;
    bool needToSetAnimatorValue;

    float value;

    public SAtkStartState1(PlayerSepcialAttack psa, int nextStateIndex, float maxValue, bool needToSetAnimatorValue)
    {
        this.psa = psa;
        this.nextStateIndex = nextStateIndex;
        this.maxValue = maxValue;
        this.needToSetAnimatorValue = needToSetAnimatorValue;
    }
    public void OnEnter()
    {
        value = 0f;
        if(needToSetAnimatorValue) psa.SetAnimatorValue(value);
    }

    public void OnExit()
    {
        value = 0f;
        if (needToSetAnimatorValue) psa.SetAnimatorValue(value);
    }

    public bool OnFixedUpdate()
    {
        // 受击
        if (PlayerController.Instance.CheckHurtAll(false)) return psa.SwitchState(0);

        value += Time.fixedDeltaTime;
        if (needToSetAnimatorValue) psa.SetAnimatorValue(value);

        if (value >= maxValue)
        {
            return psa.SwitchState(nextStateIndex);
        }

        if (PlayerController.Instance.CheckSpecialAttackOverByPlayer()) return psa.SwitchState(0);
        // 忽略按键
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);

        return false;
    }
}

/* 播放攻击动画，没有其他操作 */
public class SAtkReleaseState1 : ISubState
{
    PlayerSepcialAttack psa;
    int nextStateIndex;


    public SAtkReleaseState1(PlayerSepcialAttack psa, int nextStateIndex)
    {
        this.psa = psa;
        this.nextStateIndex = nextStateIndex;
    }
    public void OnEnter()
    {
        psa.attackOver = false;
    }

    public void OnExit()
    {
    }

    public bool OnFixedUpdate()
    {
        // 受击
        if (PlayerController.Instance.CheckHurtAll(false)) return psa.SwitchState(0);

        /* 攻击结束 */
        if (psa.attackOver)
        {
            return psa.SwitchState(0);
        }

        // 忽略按键
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);

        return false;
    }
}

/* 播放攻击动画，期间再次输入x可进行下一段攻击 */
public class SAtkReleaseState2 : ISubState
{
    PlayerSepcialAttack psa;
    int nextStateIndex;


    public SAtkReleaseState2(PlayerSepcialAttack psa, int nextStateIndex)
    {
        this.psa = psa;
        this.nextStateIndex = nextStateIndex;
    }
    public void OnEnter()
    {
        psa.canReInput = false;
        psa.canReadReInputs = false;
        psa.attackOver = false;
    }

    public void OnExit()
    {
    }

    public bool OnFixedUpdate()
    {
        // 受击
        if (PlayerController.Instance.CheckHurtAll(false)) return psa.SwitchState(0);

        /* 攻击结束 */
        if (psa.attackOver)
        {
            return psa.SwitchState(0);
        }

        /* 预输入 */
        if (psa.canReInput)
        {
            PlayerController.Instance.ReInputAttackNormal();
        }
        else
        {
            PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        }

        /* 检测输入 */
        if (psa.canReadReInputs)
        {
            PlayerController.Instance.RescueReInput();

            if (InputController.Instance.AttackNormalButtonDown)
            {
                return psa.SwitchState(nextStateIndex);
            }
        }

        // 忽略按键
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);

        return false;
    }
}
/* 播放攻击动画，期间长按x可反复攻击直到上限，松开x以结束 */
public class SAtkReleaseState3 : ISubState
{
    PlayerSepcialAttack psa;
    int nextStateIndex;
    float maxValue;

    float value;


    public SAtkReleaseState3(PlayerSepcialAttack psa, int nextStateIndex,float maxValue)
    {
        this.psa = psa;
        this.nextStateIndex = nextStateIndex;
        this.maxValue = maxValue;
    }
    public void OnEnter()
    {
        psa.attackOver = false;
        value = 0f;
    }

    public void OnExit()
    {
        value = 0f;
    }

    public bool OnFixedUpdate()
    {
        // 受击
        if (PlayerController.Instance.CheckHurtAll(false)) return psa.SwitchState(0);

        value += Time.fixedDeltaTime;

        if (value >= maxValue || PlayerController.Instance.CheckSpecialAttackOverByPlayer())
        {
            return psa.SwitchState(nextStateIndex);
        }

        // 忽略按键
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        PlayerController.Instance.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);

        return false;
    }
}
