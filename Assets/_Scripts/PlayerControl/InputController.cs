using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputController : MonoBehaviour
{
    public static InputController Instance;

    InputControls controls;

    [Header("基础操作")]
    public Vector2 InputDirection;
    public bool JumpButtonDown;
    public bool JumpButtonPress;
    float delayInputTime;
    float _delayInputTime = 0.2f;
    public bool RushButtonDown;

    public bool LastItemButtonDown;
    public bool NextItemButtonDown;
    public bool UseItemButtonDown;
    public bool InteractButtonDown;
    public bool InteractButtonPress;
    public bool SwitchInteractButtonDown;
    public bool CallMenuButtonDown;

    public bool AltCharButtonDown;
    public bool AltCharButtonPress;
    public bool ToOceanButtonDown;
    float altCharPressTime;
    [SerializeField] float _altCharPressTime = 5f;

    public int LookVerticalValue;
    bool lookUpButtonPress;
    bool lookDownButtonPress;

    [Header("武器")]
    bool attackButtonDown;
    public bool AttackButtonPress;
    public bool AttackNormalButtonDown;
    public bool AttackUpButtonDown;
    public bool AttackDownButtonDown;
    public bool AttackSpecialPress;
    float attackSpecialPressTime;
    [SerializeField] float _attackSpecialPressTime = 0.5f;
    public bool AltAttackButtonDown;

    [Header("魔法技能")]
    public bool SwitchMagicButtonDown;
    bool NButtonDown;
    bool SButtonDown;
    bool WButtonDown;
    bool EButtonDown;
    public bool[] MagicButtonDowns;

    [Header("弹奏")]
    public bool GuitarButtonDown;
    public Vector2 MusicDirection;
    public Vector2 TuneDirection;
    bool music_1;
    bool music_2;
    bool music_3;
    bool music_4;
    bool music_5;
    bool music_6;
    bool music_7;
    bool music_8;
    public bool[] MusicBursts = new bool[8];
    [SerializeField] int musicPress;
    public int MusicIndex;
    public bool BreakMusicButtonDown;

    public Vector2 NavigateDirection
    {
        get
        {
            return controls.UIControls.Navigate.ReadValue<Vector2>();
        }
    }
    Action<InputAction.CallbackContext> EscapeAction;
    Action<InputAction.CallbackContext>[] LR1Action = new Action<InputAction.CallbackContext>[2];
    Action<InputAction.CallbackContext>[] LR2Action = new Action<InputAction.CallbackContext>[2];
    Action<InputAction.CallbackContext> SubmitAction;
    Action<InputAction.CallbackContext> CancelAction;
    Action<InputAction.CallbackContext> DeleteAction;
    Action<InputAction.CallbackContext> NavigateAction;


    public void SwitchCharInput()
    {
        Debug.Log("启用角色输入");
        controls.CharControls.Enable();
        controls.UIControls.Disable();
    }
    public void SwitchUIInput()
    {
        Debug.Log("启用UI输入");
        controls.CharControls.Disable();
        controls.UIControls.Enable();
    }
    public void InactivateInput()
    {
        Debug.Log("禁用输入");
        controls.CharControls.Disable();
        controls.UIControls.Disable();
    }


    #region UI Panel添加/删除按键

    public void AddEscapeAction(Action<InputAction.CallbackContext> act, bool add = true)
    {
        if (EscapeAction != null) controls.UIControls.Escape.started -= EscapeAction;
        if (add)
        {
            controls.UIControls.Escape.started += act;
            EscapeAction = act;
        }
    }
    public void AddLR1Action(Action<InputAction.CallbackContext> act1, Action<InputAction.CallbackContext> act2, bool add = true)
    {
        if (LR1Action[0] != null) controls.UIControls.Last1.started -= LR1Action[0];
        if (LR1Action[1] != null) controls.UIControls.Next1.started -= LR1Action[1];
        if (add)
        {
            controls.UIControls.Last1.started += act1;
            controls.UIControls.Next1.started += act2;
            LR1Action[0] = act1;
            LR1Action[1] = act2;
        }
    }
    public void AddLR2Action(Action<InputAction.CallbackContext> act1, Action<InputAction.CallbackContext> act2, bool add = true)
    {
        if (LR2Action[0] != null) controls.UIControls.Last2.started -= LR2Action[0];
        if (LR2Action[1] != null) controls.UIControls.Next2.started -= LR2Action[1];
        if (add)
        {
            controls.UIControls.Last2.started += act1;
            controls.UIControls.Next2.started += act2;
            LR2Action[0] = act1;
            LR2Action[1] = act2;
        }
    }
    public void AddSubmitAction(Action<InputAction.CallbackContext> act, bool add = true)
    {
        if (SubmitAction != null) controls.UIControls.Submit.started -= SubmitAction;
        if (add)
        {
            controls.UIControls.Submit.started += act;
            SubmitAction = act;
        }
    }
    public void AddCancelAction(Action<InputAction.CallbackContext> act, bool add = true)
    {
        if (CancelAction != null) controls.UIControls.Cancel.started -= CancelAction;
        if (add)
        {
            controls.UIControls.Cancel.started += act;
            CancelAction = act;
        }
    }
    public void AddDeleteAction(Action<InputAction.CallbackContext> act, bool add = true)
    {
        if (DeleteAction != null) controls.UIControls.Delete.started -= DeleteAction;
        if (add)
        {
            controls.UIControls.Delete.started += act;
            DeleteAction = act;
        }
    }
    public void AddNavigateAction(Action<InputAction.CallbackContext> act, bool add = true)
    {
        if (NavigateAction != null)
        {
            controls.UIControls.Navigate.performed -= NavigateAction;
            //Debug.Log("删除NavigateAction" + NavigateAction.ToString());
        }
        if (add)
        {
            controls.UIControls.Navigate.performed += act;
            NavigateAction = act;
            //Debug.Log("添加NavigateAction" + NavigateAction.ToString());
        }
    }


    #endregion


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        controls = new InputControls();
        MagicButtonDowns = new bool[4];

        /* 输入事件 */
        controls.CharControls.Jump.started += Jump_started;
        controls.CharControls.Jump.canceled += Jump_canceled;
        controls.CharControls.Rush.started += Rush_started;

        controls.CharControls.UseItem.started += UseItem_started;
        controls.CharControls.LastItem.started += LastItem_started;
        controls.CharControls.NextItem.started += NextItem_started;
        controls.CharControls.Interact.started += Interact_started;
        controls.CharControls.Interact.canceled += Interact_canceled;
        controls.CharControls.SwitchInteract.started += SwitchInteract_started;

        controls.CharControls.CallMenu.performed += CallMenu_performed;
        controls.CharControls.ShowFastMap.performed += ShowFastMap_performed;
        controls.CharControls.ExitFastMap.performed += ExitFastMap_performed;

        controls.CharControls.AltChar.started += AltChar_started;
        controls.CharControls.AltChar.canceled += AltChar_canceled;

        controls.CharControls.LookUp.performed += LookUp_performed;
        controls.CharControls.LookUp.canceled += LookUp_canceled;
        controls.CharControls.LookDown.performed += LookDown_performed;
        controls.CharControls.LookDown.canceled += LookDown_canceled;

        controls.CharControls.Guitar.performed += Guitar_performed;
        controls.CharControls.Music1.started += Music1_started;
        controls.CharControls.Music1.canceled += Music1_canceled;
        controls.CharControls.Music2.started += Music2_started;
        controls.CharControls.Music2.canceled += Music2_canceled;
        controls.CharControls.Music3.started += Music3_started;
        controls.CharControls.Music3.canceled += Music3_canceled;
        controls.CharControls.Music4.started += Music4_started;
        controls.CharControls.Music4.canceled += Music4_canceled;
        controls.CharControls.Music5.started += Music5_started;
        controls.CharControls.Music5.canceled += Music5_canceled;
        controls.CharControls.Music6.started += Music6_started;
        controls.CharControls.Music6.canceled += Music6_canceled;
        controls.CharControls.Music7.started += Music7_started;
        controls.CharControls.Music7.canceled += Music7_canceled;
        controls.CharControls.Music8.started += Music8_started;
        controls.CharControls.Music8.canceled += Music8_canceled;
        controls.CharControls.BreakMusic.started += BreakMusic_started;
        controls.CharControls.MusicBurst1.performed += MusicBurst1_performed;
        controls.CharControls.MusicBurst2.performed += MusicBurst2_performed;
        controls.CharControls.MusicBurst3.performed += MusicBurst3_performed;
        controls.CharControls.MusicBurst4.performed += MusicBurst4_performed;
        controls.CharControls.MusicBurst5.performed += MusicBurst5_performed;
        controls.CharControls.MusicBurst6.performed += MusicBurst6_performed;
        controls.CharControls.MusicBurst7.performed += MusicBurst7_performed;
        controls.CharControls.MusicBurst8.performed += MusicBurst8_performed;

        controls.CharControls.Attack.started += Attack_started;
        controls.CharControls.Attack.canceled += Attack_canceled;
        controls.CharControls.AltAttack.started += AltAttack_started; ;

        controls.CharControls.SwitchMagic.started += SwitchMagic_started;
        controls.CharControls.SkillN.started += SkillN_started;
        controls.CharControls.SkillS.started += SkillS_started;
        controls.CharControls.SkillW.started += SkillW_started;
        controls.CharControls.SkillE.started += SkillE_started;

        controls.CharControls.Test.started += Test_started;


        //SwitchCharInput();
    }


    private void Test_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        PlayerController.Instance.Test();
        //InitiateInputState();
    }


    #region 输入事件

    /* 跳跃 */
    private void Jump_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        JumpButtonDown = true;
        JumpButtonPress = true;
        delayInputTime = 0;
    }
    private void Jump_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        JumpButtonPress = false;
    }
    /* 冲刺 */
    private void Rush_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        RushButtonDown = true;
    }
    /* 道具 */
    private void LastItem_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        LastItemButtonDown = true;
    }

    private void NextItem_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        NextItemButtonDown = true;
    }
    private void UseItem_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        UseItemButtonDown = true;
    }
    /* 互动 */
    private void Interact_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        InteractButtonDown = true;
        InteractButtonPress = true;
    }
    private void Interact_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        InteractButtonPress = false;
    }
    private void SwitchInteract_started(InputAction.CallbackContext obj)
    {
        SwitchInteractButtonDown = true;
    }
    /* 切人 */
    private void AltChar_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        AltCharButtonDown = true;
        AltCharButtonPress = true;
        altCharPressTime = 0;
    }
    private void AltChar_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        AltCharButtonPress = false;
    }

    /* 上下看 */
    private void LookUp_performed(InputAction.CallbackContext obj)
    {
        lookUpButtonPress = true;
    }
    private void LookUp_canceled(InputAction.CallbackContext obj)
    {
        lookUpButtonPress = false;
    }
    private void LookDown_performed(InputAction.CallbackContext obj)
    {
        lookDownButtonPress = true;
    }
    private void LookDown_canceled(InputAction.CallbackContext obj)
    {
        lookDownButtonPress = false;
    }


    /* 菜单 */
    private void CallMenu_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        CallMenuButtonDown = true;
        //Debug.Log("CallMenu_performed");
    }
    private void ShowFastMap_performed(InputAction.CallbackContext obj)
    {
        Debug.Log("ShowFastMap_performed");
    }
    private void ExitFastMap_performed(InputAction.CallbackContext obj)
    {
        //Debug.Log("ExitFastMap_performed");
    }
    /* 吉他 */
    private void Guitar_performed(InputAction.CallbackContext obj)
    {
        GuitarButtonDown = true;
    }
    private void Music1_started(InputAction.CallbackContext obj)
    {
        music_1 = true;
        musicPress |= 0b00000001;
    }
    private void Music1_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b11111110;
    }
    private void Music2_started(InputAction.CallbackContext obj)
    {
        music_2 = true;
        musicPress |= 0b00000010;
    }
    private void Music2_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b11111101;
    }
    private void Music3_started(InputAction.CallbackContext obj)
    {
        music_3 = true;
        musicPress |= 0b00000100;
    }
    private void Music3_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b11111011;
    }
    private void Music4_started(InputAction.CallbackContext obj)
    {
        music_4 = true;
        musicPress |= 0b00001000;
    }
    private void Music4_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b11110111;
    }
    private void Music5_started(InputAction.CallbackContext obj)
    {
        music_5 = true;
        musicPress |= 0b00010000;
    }
    private void Music5_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b11101111;
    }
    private void Music6_started(InputAction.CallbackContext obj)
    {
        music_6 = true;
        musicPress |= 0b00100000;
    }
    private void Music6_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b11011111;
    }
    private void Music7_started(InputAction.CallbackContext obj)
    {
        music_7 = true;
        musicPress |= 0b01000000;
    }
    private void Music7_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b10111111;
    }
    private void Music8_started(InputAction.CallbackContext obj)
    {
        music_8 = true;
        musicPress |= 0b10000000;
    }
    private void Music8_canceled(InputAction.CallbackContext obj)
    {
        musicPress &= 0b01111111;
    }
    private void BreakMusic_started(InputAction.CallbackContext obj)
    {
        BreakMusicButtonDown = true;
    }
    private void MusicBurst1_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[0] = true;
    }
    private void MusicBurst2_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[1] = true;
    }
    private void MusicBurst3_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[2] = true;
    }
    private void MusicBurst4_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[3] = true;
    }
    private void MusicBurst5_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[4] = true;
    }
    private void MusicBurst6_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[5] = true;
    }
    private void MusicBurst7_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[6] = true;
    }
    private void MusicBurst8_performed(InputAction.CallbackContext obj)
    {
        MusicBursts[7] = true;
    }


    /* 攻击 */
    private void Attack_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        attackButtonDown = true;
        AttackButtonPress = true;
        attackSpecialPressTime = 0;
    }
    private void Attack_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        AttackButtonPress = false;
    }
    private void AltAttack_started(InputAction.CallbackContext obj)
    {
        AltAttackButtonDown = true;
    }
    /* 魔法技能 */
    private void SwitchMagic_started(InputAction.CallbackContext obj)
    {
        SwitchMagicButtonDown = true;
    }
    private void SkillN_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        NButtonDown = true;
    }
    private void SkillS_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        SButtonDown = true;
    }
    private void SkillW_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        WButtonDown = true;
    }
    private void SkillE_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        EButtonDown = true;
    }

    #endregion


    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    void Start()
    {


    }

    void Update()
    {
        GetInputDirection();
        GetLookVerticalValue();
        GetTuneDirection();
        GetMusicIndex();

        DelayJumpInput();
        ToOceanCheck();
        AttackCheck();
        MusicMagicSkillCheck();
    }


    void GetInputDirection()
    {
        InputDirection = controls.CharControls.Move.ReadValue<Vector2>();
        InputDirection = new Vector2(Mathf.Round(InputDirection.x), Mathf.Round(InputDirection.y));
    }
    void GetLookVerticalValue()
    {
        if (lookUpButtonPress && lookDownButtonPress)
        {
            if (LookVerticalValue != 0)
            {
                CameraFollowController.Instance.ResetOffset();
            }
            LookVerticalValue = 0;
        }
        else if (lookUpButtonPress)
        {
            LookVerticalValue = 1;
        }
        else if (lookDownButtonPress)
        {
            LookVerticalValue = -1;
        }
        else
        {
            if (LookVerticalValue != 0)
            {
                CameraFollowController.Instance.ResetOffset();
            }
            LookVerticalValue = 0;
        }
    }

    void GetMusicIndex()
    {
        MusicDirection = new Vector2(Mathf.Round(MusicDirection.x), Mathf.Round(MusicDirection.y));

        if (music_1)
        {
            MusicIndex = 1;
            resetMusic();
        }
        else if (music_2)
        {
            MusicIndex = 3;
            resetMusic();
        }
        else if (music_3)
        {
            MusicIndex = 5;
            resetMusic();
        }
        else if (music_4)
        {
            MusicIndex = 6;
            resetMusic();
        }
        else if (music_5)
        {
            MusicIndex = 8;
            resetMusic();
        }
        else if (music_6)
        {
            MusicIndex = 10;
            resetMusic();
        }
        else if (music_7)
        {
            MusicIndex = 12;
            resetMusic();
        }
        else if (music_8)
        {
            MusicIndex = 13;
            resetMusic();
        }
        else
        {
            if (MusicIndex == 1 && (musicPress & 0b00000001) > 0) return;
            if (MusicIndex == 3 && (musicPress & 0b00000010) > 0) return;
            if (MusicIndex == 5 && (musicPress & 0b00000100) > 0) return;
            if (MusicIndex == 6 && (musicPress & 0b00001000) > 0) return;
            if (MusicIndex == 8 && (musicPress & 0b00010000) > 0) return;
            if (MusicIndex == 10 && (musicPress & 0b00100000) > 0) return;
            if (MusicIndex == 12 && (musicPress & 0b01000000) > 0) return;
            if (MusicIndex == 13 && (musicPress & 0b10000000) > 0) return;

            if ((musicPress & 0b00000001) > 0) MusicIndex = 1;
            else if ((musicPress & 0b00000010) > 0) MusicIndex = 3;
            else if ((musicPress & 0b00000100) > 0) MusicIndex = 5;
            else if ((musicPress & 0b00001000) > 0) MusicIndex = 6;
            else if ((musicPress & 0b00010000) > 0) MusicIndex = 8;
            else if ((musicPress & 0b00100000) > 0) MusicIndex = 10;
            else if ((musicPress & 0b01000000) > 0) MusicIndex = 12;
            else if ((musicPress & 0b10000000) > 0) MusicIndex = 13;
            else MusicIndex = 0;
        }
    }
    void resetMusic()
    {
        music_1 = false;
        music_2 = false;
        music_3 = false;
        music_4 = false;
        music_5 = false;
        music_6 = false;
        music_7 = false;
        music_8 = false;
    }
    void GetTuneDirection()
    {
        TuneDirection = controls.CharControls.Tune.ReadValue<Vector2>();
        TuneDirection = new Vector2(Mathf.Round(TuneDirection.x), Mathf.Round(TuneDirection.y));
    }

    void DelayJumpInput()
    {
        if (JumpButtonDown)
        {
            delayInputTime += Time.deltaTime;
            if (delayInputTime >= _delayInputTime) JumpButtonDown = false;
        }
    }


    void ToOceanCheck()
    {
        if (AltCharButtonPress)
        {
            /* 长按进入意识之海 */
            altCharPressTime += Time.deltaTime;
            if (altCharPressTime >= _altCharPressTime)
            {
                ToOceanButtonDown = true;
            }
        }
    }

    void AttackCheck()
    {
        if (AttackButtonPress)
        {
            /* 长按进入特殊攻击 */
            attackSpecialPressTime += Time.deltaTime;
            if (attackSpecialPressTime >= _attackSpecialPressTime)
            {
                attackButtonDown = false;
                AttackSpecialPress = true;
            }
        }
        else if (attackButtonDown)
        {
            /* 未进入特殊攻击，进行普通攻击 */
            attackButtonDown = false;
            switch (InputDirection.y)
            {
                case 1: AttackUpButtonDown = true; break;
                case 0: AttackNormalButtonDown = true; break;
                case -1: AttackDownButtonDown = true; break;
                default: break;
            }
        }
        else if (!AttackButtonPress && AttackSpecialPress)
        {
            /* 进入特殊攻击后松开按键 */
            AttackSpecialPress = false;
        }
    }

    void MusicMagicSkillCheck()
    {
        /* 检测弹奏 */
        /* -------- */


        SkillCheck();
        SetSkillButtonDownFalse();
    }


    void SkillCheck()
    {
        if (NButtonDown)
        {
            NButtonDown = false;
            MagicButtonDowns[0] = true;
        }
        if (SButtonDown)
        {
            SButtonDown = false;
            MagicButtonDowns[3] = true;
        }
        if (WButtonDown)
        {
            WButtonDown = false;
            MagicButtonDowns[1] = true;
        }
        if (EButtonDown)
        {
            EButtonDown = false;
            MagicButtonDowns[2] = true;
        }

    }


    void SetSkillButtonDownFalse()
    {
        NButtonDown = false;
        SButtonDown = false;
        WButtonDown = false;
        EButtonDown = false;
    }

}
