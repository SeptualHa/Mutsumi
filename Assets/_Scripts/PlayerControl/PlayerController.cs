using BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        physicsCheck = GetComponent<PhysicsCheck>();


        #region 初始化状态列表
        playerSuperStates.Add(e_PlayerSuperStateType.Default, new PlayerDefaultSuperState(this));
        playerSuperStates.Add(e_PlayerSuperStateType.Attack, new PlayerAttackSuperState(this));
        playerSuperStates.Add(e_PlayerSuperStateType.AltChar, new PlayerAltCharSuperState(this));

        playerStates.Add(e_PlayerStateType.Default, new PlayerDefaultState(this));
        playerStates.Add(e_PlayerStateType.Ground, new PlayerGroundState(this));
        playerStates.Add(e_PlayerStateType.Air, new PlayerAirState(this));
        playerStates.Add(e_PlayerStateType.Rush, new PlayerRushState(this));
        playerStates.Add(e_PlayerStateType.Interact, new PlayerInteractState(this));
        playerStates.Add(e_PlayerStateType.Ladder, new PlayerLadderState(this));
        playerStates.Add(e_PlayerStateType.Zipline, new PlayerZiplineState(this));
        playerStates.Add(e_PlayerStateType.Float, new PlayerFloatState(this));
        playerStates.Add(e_PlayerStateType.Collapsed, new PlayerCollapsedState(this));
        playerStates.Add(e_PlayerStateType.Wall, new PlayerWallState(this));
        playerStates.Add(e_PlayerStateType.JumpWall, new PlayerJumpWallState(this));
        playerStates.Add(e_PlayerStateType.Item, new PlayerItemState(this));
        playerStates.Add(e_PlayerStateType.Magic, new PlayerMagicState(this));
        playerStates.Add(e_PlayerStateType.Guitar, new PlayerGuitarState(this));
        playerStates.Add(e_PlayerStateType.AttackRelease, new PlayerAttackState(this));
        playerStates.Add(e_PlayerStateType.AttackSpecial, new PlayerAttackSpecialState(this));
        playerStates.Add(e_PlayerStateType.Execute, new PlayerExecuteState(this));
        playerStates.Add(e_PlayerStateType.AltChar, new PlayerAltCharState(this));
        playerStates.Add(e_PlayerStateType.AltCharAttack, new PlayerAltCharAttackState(this));
        playerStates.Add(e_PlayerStateType.XvAttack, new XvAttackState(this));
        playerStates.Add(e_PlayerStateType.Dead, new PlayerDeadState(this));
        playerStates.Add(e_PlayerStateType.WakeUp, new PlayerWakeUpState(this));
        #endregion

    }
    void InitiateData()
    {
    }
    void SaveData()
    {
        GameManager.Instance.TrySaveData();
    }



    /* 是否获得能力 */
    private bool unlockJumpAir
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.UnlockJumpAir;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.UnlockJumpAir = value;
            SaveData();
        }
    }
    private bool unlockRushMtm
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.UnlockRushMtm;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.UnlockRushMtm = value;
            SaveData();
        }
    }
    private bool unlockRushMts
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.UnlockRushMts;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.UnlockRushMts = value;
            SaveData();
        }
    }
    private bool unlockWallSlide
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.UnlockWallSlide;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.UnlockWallSlide = value;
            SaveData();
        }
    }

    public bool IsMortis;
    public bool IsDying;

    public bool IsCounter; // 反击状态，暂时不做


    [Header("角色参数")]
    [SerializeField] MtmParameter parameter;
    public float XvModifier
    {
        get
        {
            return parameter.xvModifier;
        }
    }
    public float ExecuteModifier_1
    {
        get
        {
            return parameter.executeModifier_1;
        }
    }
    public float ExecuteModifier_2
    {
        get
        {
            return parameter.executeModifier_2;
        }
    }
    public float ExecuteGetDust_1
    {
        get
        {
            return parameter.executeGetDust_1;
        }
    }
    public float ExecuteGetDust_2
    {
        get
        {
            return parameter.executeGetDust_2;
        }
    }


    [Header("角色状态")]
    [SerializeField] private bool canNotMove; // 由于惯性、反冲等获得外部的力
    [SerializeField] private float defaultCanNotMoveTime = 0.04f;
    private float canNotMoveTimeCounter;

    [Space]
    public bool inSuperState;
    [SerializeField] private e_PlayerSuperStateType currentSuperState;
    private Dictionary<e_PlayerSuperStateType, IState> playerSuperStates = new Dictionary<e_PlayerSuperStateType, IState>();
    [SerializeField] private e_PlayerStateType currentState;
    [SerializeField] private e_PlayerStateType lastState;
    private Dictionary<e_PlayerStateType, IState> playerStates = new Dictionary<e_PlayerStateType, IState>();



    [Space]
    [SerializeField] private Vector2 musicDirection;
    [Space]
    [SerializeField] private bool isFloating;
    private int faceDirection;
    private bool jumpNormalPress;
    private bool playJumpAirAnimation;
    [SerializeField] private bool coyoteTimeOver;
    private bool canJumpAir = true;
    private bool canRush = true; // 是否可以再次使用：滞空只能用1次，除非再次接触地面等
    private bool cdRushOver = true; // 是否可以再次使用：cd是否结束
    private bool cdAltOver = true; // 是否可以再次使用：cd是否结束
    private Vector2 rushDirection;

    private float moveSpeed
    {
        get
        {
            return IsMortis ? parameter.mtsRunSpeed : parameter.mtmRunSpeed;
        }
    }
    private float jumpNormalForce
    {
        get
        {
            return IsMortis ? parameter.mtsJumpSpeed : parameter.mtmJumpSpeed;
        }
    }
    private float rushSpeed
    {
        get
        {
            return IsMortis ? parameter.mtsRushSpeed : parameter.mtmRushSpeed;
        }
    }

    /* 手感参数 */
    private float jumpNormalForceDuration;
    [Header("手感参数")]
    [SerializeField] private float _jumpNormalForceDuration = 0.3f;
    [SerializeField] private float jumpNormalIgnoreDuration = 0.02f;
    [SerializeField] private float jumpNormalStrongDuration = 0.2f;
    private float coef_jumpNormalForceStrong;
    [SerializeField] private float _coef_jumpNormalForceStrong = 2f;
    private float coyoteTimeCounter;
    private float coyoteTime = 0.2f;

    private float cdRush;
    private float cdAlt;
    // private float rushDuration;
    // [SerializeField] private float _rushDuration = 0.2f; /* 删掉，以动画时间为标准 */

    private float jumpWallTimeCounter;
    //[SerializeField] private float parameter.jumpWallTime = 0.2f;
    private float altCharAttackTimeCounter;
    private bool canAltCharAttack;
    public bool ParrySuccess;

    private float coef_floatShift = 0.1f;
    private float fallToFloat = -2f;

    [SerializeField] private float moveToLadderSpeed = 4f; // 也用于滑索、其他互动
    [SerializeField] private float leaveLadderSpeed = 550f;
    private float leaveZiplineForce = 550f; /* 暂时未实现 */

    [SerializeField] private float maxVelocityVertical = 15f;


    [Header("战斗")]
    [SerializeField] private int reInputs = 0b00000000;
    [SerializeField] private bool attackWithMove;
    [SerializeField] private bool attackEnd;
    public int attackStep;
    [SerializeField] private float attackVeloctyX = 999f;
    [SerializeField] private float attackVeloctyY = 999f;
    [SerializeField] private float attackGravity = 999f;


    /* 自身组件 */
    private Rigidbody2D rb;  // 调试完成后改为 private
    private BoxCollider2D col;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    //private AnimatorOverrideController overrideController;
    private PhysicsCheck physicsCheck;
    [Header("获取组件等")]
    [SerializeField] private AnimatorOverrideController mutsumiAnimator;
    [SerializeField] private AnimatorOverrideController mortisAnimator;
    [SerializeField] private FXController fXController;
    [SerializeField] private Hurt hurt;
    //[SerializeField] private PlayerHurt hurt1;
    public Transform TopPoint;
    public Transform BottomPoint;
    public Transform RightPoint;
    public Transform LeftPoint;
    public Transform FlyItemStartPoint;
    /* 其他组件 */
    //public GameObject InteractMark; // 临时交互提示
    //private int tryFaceDirection;

    List<Collider2D> ignorePlatforms = new List<Collider2D>();  // 已忽略的平台
    [Space]
    List<Interactable> interactables = new List<Interactable>();  // 可互动的物品列表

    [Header("互动处决")]
    [SerializeField] private Interactable currentInteractable = null;  // 当前将要互动物品
    private int currentInteractableIndex;
    private bool canInteract; // 可否与当前物品互动
    [SerializeField] private Ladder currentLadder;
    private Vector2 ladderPos;
    [SerializeField] private Zipline currentZipline;
    [SerializeField] public Interactable CurrentInteracting;
    [Space]
    List<ExecuteArea> executeAreas = new List<ExecuteArea>();  // 可处决列表
    [SerializeField] private ExecuteArea currentExecuteArea = null;  // 当前将要处决

    private Transform originParent;

    #region 动画事件
    void RaiseInteractAnimationEvent()
    {
        CurrentInteracting.OnAnimationRaiseEvent.Invoke();
    }
    #endregion


    private void Start()
    {
        CheckAnimator();

        originParent = transform.parent;
    }

    private void OnEnable()
    {
        CheckFaceDirection();
        InitiateState();

        physicsCheck.OnNewElevator.AddListener(SetPlayerTransformParent);
    }
    private void OnDisable()
    {
        physicsCheck.OnNewElevator.RemoveListener(SetPlayerTransformParent);
    }

    private void Update()
    {
        playerStates[currentState].OnUpdate();
    }

    private void FixedUpdate()
    {
        if (inSuperState) playerSuperStates[currentSuperState].OnFixedUpdate();
        playerStates[currentState].OnFixedUpdate();

        CheckCallMenu();

        /* 死亡  */
        if (!currentState.Equals(e_PlayerStateType.Dead))
        {
            CheckDead();

            CheckCanNotMoveTime();

            if (!currentState.Equals(e_PlayerStateType.AltChar) && !currentState.Equals(e_PlayerStateType.AltCharAttack))
            {
                CheckAltCD();
            }
        }

        //Debug.LogWarning($"current state = {currentState}, playerPos.y = {transform.position.y}, IsOnGround = {physicsCheck.IsOnGround}");
    }

    void InitiateState()
    {
        currentState = e_PlayerStateType.Default;
        playerStates[currentState].OnEnter();
    }

    public void SwitchState(e_PlayerStateType state)
    {
        //Debug.Log(">>>try switch state : " + currentState.ToString() + " -> " + state.ToString());

        //if (state == currentState) return;

        lastState = currentState;
        currentState = state;

        playerStates[lastState].OnExit();
        playerStates[currentState].OnEnter();
    }

    public void SwitchSuperState(e_PlayerSuperStateType state)
    {
        playerSuperStates[currentSuperState].OnExit();
        currentSuperState = state;
        playerSuperStates[currentSuperState].OnEnter();
    }
    public void SetInSuperState(bool enter)
    {
        inSuperState = enter;
    }



    #region 用户输入

    public void IgnoreInput(ref bool button)
    {
        button = false;
    }
    public void IgnoreInput(ref bool[] buttons)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i] = false;
        }
    }
    public void ReInputAltChar()
    {
        if (!InputController.Instance.AltCharButtonDown) return;
        InputController.Instance.AltCharButtonDown = false;
        reInputs |= 0b10000000;
        Debug.Log("reInput() get RushButtonDown");
    }
    public void ReInputRush()
    {
        if (!InputController.Instance.RushButtonDown) return;
        InputController.Instance.RushButtonDown = false;
        reInputs |= 0b01000000;
        Debug.Log("reInput() get RushButtonDown");
    }
    public void ReInputJump()
    {
        if (!InputController.Instance.JumpButtonDown) return;
        InputController.Instance.JumpButtonDown = false;
        reInputs |= 0b00100000;
        Debug.Log("reInput() get JumpButtonDown");
    }
    public void ReInputAttackNormal()
    {
        if (!InputController.Instance.AttackNormalButtonDown) return;
        InputController.Instance.AttackNormalButtonDown = false;
        reInputs &= 0b11110000;
        reInputs |= 0b00000100;
        Debug.Log("reInput() get AttackNormalButtonDown");
    }
    public void ReInputAttackUp()
    {
        if (!InputController.Instance.AttackUpButtonDown) return;
        InputController.Instance.AttackUpButtonDown = false;
        reInputs &= 0b11110000;
        reInputs |= 0b00000010;
        Debug.Log("reInput() get AttackUpButtonDown");
    }
    public void ReInputAttackDown()
    {
        if (!InputController.Instance.AttackDownButtonDown) return;
        InputController.Instance.AttackDownButtonDown = false;
        reInputs &= 0b11110000;
        reInputs |= 0b00000001;
        Debug.Log("reInput() get AttackDownButtonDown");
    }
    public void ReInputAltAttack()
    {
        if (!InputController.Instance.AltAttackButtonDown) return;
        InputController.Instance.AltAttackButtonDown = false;
        reInputs &= 0b11110000;
        reInputs |= 0b00001000;
        Debug.Log("reInput() get AltAttackButtonDown");
    }
    public void RescueReInput()
    {
        if (reInputs == 0) return;

        if ((reInputs & 0b10000000) > 0) InputController.Instance.AltCharButtonDown = true;
        else if ((reInputs & 0b01000000) > 0) InputController.Instance.RushButtonDown = true;
        else if ((reInputs & 0b00100000) > 0) InputController.Instance.JumpButtonDown = true;
        else if ((reInputs & 0b00000100) > 0) InputController.Instance.AttackNormalButtonDown = true;
        else if ((reInputs & 0b00000010) > 0) InputController.Instance.AttackUpButtonDown = true;
        else if ((reInputs & 0b00000001) > 0) InputController.Instance.AttackDownButtonDown = true;
        else if ((reInputs & 0b00001000) > 0) InputController.Instance.AltAttackButtonDown = true;

        ClearReInputs();
    }
    public void ClearReInputs()
    {
        reInputs = 0b00000000;
    }

    public void CheckMoveNormal(bool air = false)
    {
        if (hurt.IsKnocked || canNotMove) return;

        if (InputController.Instance.InputDirection.x != faceDirection)
        {
            StopMoveNormal(air);
            return;
        }

        switch ((int)InputController.Instance.InputDirection.x)
        {
            case 0: StopMoveNormal(air); break;
            case 1:
            case -1: MoveNormal(air); break;
            default: break;
        }
    }

    public void CheckLookVertical()
    {
        switch (InputController.Instance.LookVerticalValue)
        {
            case 1:
                LookUp();
                break;
            case -1:
                LookDown();
                break;
            default: break;
        }

        void LookUp()
        {
            CameraFollowController.Instance.LookVertical(parameter.lookVerticalDistance);
        }
        void LookDown()
        {
            CameraFollowController.Instance.LookVertical(-parameter.lookVerticalDistance);
        }
    }

    public bool CheckJumpFromWall()
    {
        if (!InputController.Instance.JumpButtonDown) return false;
        InputController.Instance.JumpButtonDown = false;


        jumpNormalPress = true;
        jumpNormalForceDuration = 0;
        coef_jumpNormalForceStrong = 1;

        // 反向
        ReverseFaceDirection();
        jumpWallTimeCounter = 0;

        SwitchState(e_PlayerStateType.JumpWall);
        return true;
    }

    public bool CheckJumpNormalOrAir()
    {
        if (physicsCheck.IsOnGround && !isFloating) return CheckJumpNormal();
        else return CheckJumpAir();
    }

    public bool CheckJumpNormal()
    {
        if (!InputController.Instance.JumpButtonDown) return false;
        InputController.Instance.JumpButtonDown = false;

        // 向下跳
        if (physicsCheck.IsOnPlatform && InputController.Instance.InputDirection.y == -1)
        {
            JumpDown();
        }
        // 一段普通跳跃
        else
        {
            jumpNormalPress = true;
            jumpNormalForceDuration = 0;
            coef_jumpNormalForceStrong = 1;

            coyoteTimeOver = true;
        }

        SwitchState(e_PlayerStateType.Air);
        return true;

    }

    public void CheckJumpNormalPress()
    {
        if (jumpNormalPress && InputController.Instance.JumpButtonPress)
        {
            JumpNormal();
        }
        else
        {
            jumpNormalPress = false;
        }
    }

    public bool CheckJumpAir()
    {
        if (!unlockJumpAir) return false;

        if (!canJumpAir) return false;

        if (InputController.Instance.JumpButtonDown)
        {
            InputController.Instance.JumpButtonDown = false;
            canJumpAir = false;

            /* 跳跃方式一：直接跳 */
            //JumpAir();

            /* 跳跃方式二：长按跳 */
            jumpNormalPress = true;
            jumpNormalForceDuration = 0;
            coef_jumpNormalForceStrong = 1;
            playJumpAirAnimation = true;
            SetVelocityZero(false, true);

            SwitchState(e_PlayerStateType.Air);
            return true;
        }
        return false;
    }

    public bool CheckRush()
    {
        if (!InputController.Instance.RushButtonDown) return false;
        InputController.Instance.RushButtonDown = false;
        return CheckDoRush();
    }

    public bool CheckInteract()
    {
        if (inSuperState) return false;

        if (!currentInteractable || !canInteract)
        {
            InputController.Instance.InteractButtonDown = false;
            return false; // 没有互动物品，或者不可与物品互动
        }

        if (rb.velocity.y <= 0 && currentInteractable.PressCanInteract && InputController.Instance.InteractButtonPress)
        { }
        else if (!InputController.Instance.InteractButtonDown) return false; // 没有按键
        InputController.Instance.InteractButtonDown = false;

        e_PlayerStateType nextState = currentInteractable.NextState; // 防止屏蔽后查询不到
        currentInteractable.OnInteract.Invoke();

        /* 切换互动状态 */
        if (nextState == 0) return false;
        SwitchState(nextState);
        return true;
    }
    public void ForcedInteract(e_PlayerStateType state)
    {
        /* 强制进入互动 */
        if (state == 0) return;
        SwitchSuperState(e_PlayerSuperStateType.Default);
        SwitchState(state);
    }
    public void ForcedResetStateFromInteract()
    {
        /* 从交互重置状态 */
        if (currentState.Equals(e_PlayerStateType.Interact))
        {
            Debug.LogWarning("ForcedResetStateFromInteract");
            SwitchSuperState(e_PlayerSuperStateType.Default);
            SwitchState(e_PlayerStateType.Default);
        }
    }

    public void CheckSwitchInteract()
    {
        if (inSuperState) return;
        if (!InputController.Instance.SwitchInteractButtonDown) return; // 没有按键
        InputController.Instance.SwitchInteractButtonDown = false;
        SwitchInteract();
    }

    public bool CheckMoveLadder()
    {
        switch ((int)InputController.Instance.InputDirection.y)
        {
            case 0: StopMoveLadder(); break;
            case 1:
                {
                    if (CheckLadderEdge(1, transform.position.y)) return true;
                    MoveLadder(1); break;
                }
            case -1:
                {
                    if (CheckLadderEdge(-1, transform.position.y)) return true;
                    MoveLadder(-1); break;
                }
            default: break;
        }
        return false;
    }

    public void CheckMoveFloat()
    {
        if (hurt.IsKnocked || canNotMove) return;
        Vector2 input = InputController.Instance.InputDirection;
        MoveFloat(input.x, input.y);
    }

    public bool CheckEnterWallSlide()
    {
        if (inSuperState) return false;
        if (CheckWallSlide())
        {
            SwitchState(e_PlayerStateType.Wall);
            return true;
        }
        return false;
    }

    public bool CheckExitWallSlide()
    {
        if (!CheckWallSlide())
        {
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }
    bool CheckWallSlide()
    {
        if (!unlockWallSlide) return false;

        if (rb.velocity.y > -0.1f) return false;

        if (isFloating || physicsCheck.IsInAirflow) return false;

        if (physicsCheck.IsOnLeftWall && InputController.Instance.InputDirection.x == -1
            || physicsCheck.IsOnRightWall && InputController.Instance.InputDirection.x == 1)
        {
            return true;
        }
        return false;
    }

    public bool CheckUseItem(bool air)
    {
        if (inSuperState) return false;
        if (air && physicsCheck.IsOnGround) air = false;

        if (!InputController.Instance.UseItemButtonDown) return false;
        InputController.Instance.UseItemButtonDown = false;

        if (!EquipItem.Instance.CheckUsable(air)) return false;

        SwitchState(e_PlayerStateType.Item);
        return true;
    }

    public void CheckSwitchItem()
    {
        int flag = InputController.Instance.NextItemButtonDown ? 1 : (InputController.Instance.LastItemButtonDown ? -1 : 0);
        if (flag == 0) return;

        InputController.Instance.NextItemButtonDown = false;
        InputController.Instance.LastItemButtonDown = false;

        if (flag == 1) EquipItem.Instance.SwitchNextItem();
        else EquipItem.Instance.SwitchLastItem();
    }

    public bool CheckAltChar()
    {
        if (!InputController.Instance.AltCharButtonDown) return false;
        InputController.Instance.AltCharButtonDown = false;

        if (!PlayerDataManager.Instance.ActivePlayerData.UnlockMts) return false;

        // if (IsDying) return false;
        if (!cdAltOver) return false;

        ResetAltTimer();

        SwitchSuperState(e_PlayerSuperStateType.Default);
        SwitchState(e_PlayerStateType.AltChar);
        return true;
    }
    /*public bool CheckAltCharAgain()
    {
        if (!InputController.Instance.AltCharButtonDown) return false;
        //InputController.Instance.AltCharButtonDown = false;

        if (!ParrySuccess) return false;
        // if (IsDying) return false;

        SetParrySuccessFalse();
        SwitchState(e_PlayerStateType.AltChar);
        SwitchSuperState(e_PlayerSuperStateType.Default);
        return true;
    }*/
    public bool CheckXvAttck(bool playing = false)
    {
        if (!PlayerDataManager.Instance.ActivePlayerData.UnlockGuitar) return false;

        if (EquipWeapon.Instance.CheckXvAttack(playing))
        {
            SwitchSuperState(e_PlayerSuperStateType.Default);
            SwitchState(e_PlayerStateType.XvAttack);
            return true;
        }
        return false;
    }

    public void CheckCanAltCharAttack()
    {
        if (!canAltCharAttack) return;

        /*
        if (!InputController.Instance.AltCharButtonPress)
        {
            canAltCharAttack = false;
            return;
        }*/

        CustomTimer(ref altCharAttackTimeCounter, parameter.altCharAttackTime);
        if (altCharAttackTimeCounter >= parameter.altCharAttackTime)
        {
            canAltCharAttack = false;
        }
    }
    public bool CheckAltCharAttack()
    {
        /* 暂时弃用 */
        return false;

        /*
        if (!canAltCharAttack) return false;
        
        if (!InputController.Instance.AttackNormalButtonDown) return false;
        InputController.Instance.AttackNormalButtonDown = false;

        canAltCharAttack = false;
        ResetAltTimer();

        SwitchState(e_PlayerStateType.AltCharAttack);
        SwitchSuperState(e_PlayerSuperStateType.Default);
        return true;
        */
    }
    public void ResetAltCharAttack()
    {
        altCharAttackTimeCounter = 0;
        canAltCharAttack = true;
        cdAltOver = true;
        //SetParrySuccessFalse();
    }

    /* OnParry事件 */
    public void SetParrySuccessTrue()
    {
        ParrySuccess = true;
    }
    public void SetParrySuccessFalse()
    {
        ParrySuccess = false;
    }

    void CheckCallMenu()
    {
        if (!InputController.Instance.CallMenuButtonDown) return;
        InputController.Instance.CallMenuButtonDown = false;

        if (!PlayerDataManager.Instance.ActivePlayerData.UnlockMenu) return;

        if (currentState.Equals(e_PlayerStateType.Interact) || currentState.Equals(e_PlayerStateType.Dead)) return;

        UIMenuController.Instance.UIShow();
    }

    /* -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */
    /* -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */
    /* -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

    public bool CheckMagic(bool air, bool isPlayingGuitar = false)
    {
        int index = -1;
        for (int i = 0; i < 4; i++)
        {
            //Debug.Log($"i = {i} , length = {InputController.Instance.MagicButtonDowns.Length}");
            if (index == -1 && InputController.Instance.MagicButtonDowns[i])
            {
                index = i;
            }
            InputController.Instance.MagicButtonDowns[i] = false;
        }

        /* 未按键 */
        if (index == -1) return false;
        /* cost 不足 或 因角色物理位置而无法使用 */
        if (air && physicsCheck.IsOnGround) air = false;
        if (!EquipMagic.Instance.CheckUsable(index, air)) return false;

        /* 正在使用其他魔法，若没有则使用魔法 */
        if (!EquipMagic.Instance.TryUseMagic(index)) return false;
        if (!isPlayingGuitar) SwitchState(e_PlayerStateType.Magic);
        return true;
    }
    public bool CheckMagicEnd()
    {
        if (UIMagicDialogController.Instance.IsEnd())
        {
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }

    public bool CheckPlayGuitar()
    {
        if (!PlayerDataManager.Instance.ActivePlayerData.UnlockGuitar) return false;

        if (IsMortis) return false;
        if (physicsCheck.IsInWater || (!physicsCheck.IsOnGround && !isFloating)) return false;
        if (!InputController.Instance.GuitarButtonDown) return false;

        InputController.Instance.GuitarButtonDown = false;
        SwitchState(e_PlayerStateType.Guitar);
        return true;
    }
    public bool CheckPlayGuitarOver(ref bool playEndAnimation)
    {
        if (!InputController.Instance.GuitarButtonDown && !InputController.Instance.AttackNormalButtonDown && !physicsCheck.IsInWater) return false;

        InputController.Instance.GuitarButtonDown = false;
        InputController.Instance.AttackNormalButtonDown = false;
        playEndAnimation = true;

        SwitchState(e_PlayerStateType.Default);
        return true;
    }

    public bool CheckExecuteEnemy()
    {
        /*if (!IsMortis)
        {
            InputController.Instance.AttackNormalButtonDown = false;
            return false;
        }*/

        if (inSuperState) return false;
        if (currentExecuteArea != null && EquipWeapon.Instance.CheckExecuteEnemy())
        {
            /* 调整方向、移动到指定位置 */
            transform.localScale = new Vector3(-currentExecuteArea.GetPlayFaceDirection(), 1, 1);
            CheckFaceDirection(false);
            transform.position = currentExecuteArea.GetPlayerStartPosition();
            SetVelocityZero();
            /* 敌人进入被处决状态 */
            currentExecuteArea.SetExecutedTrue();

            SwitchSuperState(e_PlayerSuperStateType.Default);
            SwitchState(e_PlayerStateType.Execute);
            return true;
        }
        return false;
    }
    public bool CheckAttackNormal() // 外部不区分地面或空中
    {
        bool enterSuperState;
        if (EquipWeapon.Instance.CheckAttackNormal(out enterSuperState))
        {
            if (enterSuperState)
            {
                SwitchState(e_PlayerStateType.Default);
                SwitchSuperState(e_PlayerSuperStateType.Attack);
            }
            else
            {
                SwitchSuperState(e_PlayerSuperStateType.Default);
                SwitchState(e_PlayerStateType.AttackRelease);
            }
            return true;
        }
        return false;
    }
    public bool CheckAttackUp()
    {
        bool enterSuperState;
        if (EquipWeapon.Instance.CheckAttackUp(out enterSuperState, !physicsCheck.IsOnGround, isFloating))
        {
            if (enterSuperState)
            {
                SwitchState(e_PlayerStateType.Default);
                SwitchSuperState(e_PlayerSuperStateType.Attack);
            }
            else
            {
                SwitchSuperState(e_PlayerSuperStateType.Default);
                SwitchState(e_PlayerStateType.AttackRelease);
            }
            return true;
        }
        return false;
    }
    public bool CheckAttackDown()
    {
        bool enterSuperState;
        if (EquipWeapon.Instance.CheckAttackDown(out enterSuperState, !physicsCheck.IsOnGround, isFloating))
        {
            if (enterSuperState)
            {
                SwitchState(e_PlayerStateType.Default);
                SwitchSuperState(e_PlayerSuperStateType.Attack);
            }
            else
            {
                SwitchSuperState(e_PlayerSuperStateType.Default);
                SwitchState(e_PlayerStateType.AttackRelease);
            }
            return true;
        }
        return false;
    }
    public bool CheckSwitchWeapon()
    {
        if (EquipWeapon.Instance.CheckSwitchWeapon())
        {
            SwitchState(e_PlayerStateType.Default);
            SwitchSuperState(e_PlayerSuperStateType.Attack);

            return true;
        }
        return false;
    }
    public bool CheckSpecialAttack()
    {
        if (EquipWeapon.Instance.CheckSpecialAttack(!physicsCheck.IsOnGround, isFloating))
        {
            SwitchSuperState(e_PlayerSuperStateType.Default);
            SwitchState(e_PlayerStateType.AttackSpecial);
            return true;
        }
        return false;
    }
    public bool CheckSpecialAttackOverByPlayer()
    {
        if (InputController.Instance.AttackSpecialPress) return false;

        //SwitchState(EPlayerStateType.Default);
        return true;
    }
    public void CheckSpecialAttackNextState()
    {
        if (currentState == e_PlayerStateType.AttackSpecial)
        {
            if (CheckSpecialAttack()) return;
            SwitchState(e_PlayerStateType.Default);
        }
    }

    public int GetFaceDirection()
    {
        return faceDirection;
    }
    public void SetFaceDirection(int direction)
    {
        if (direction == 0) return;
        faceDirection = direction;
    }

    public void CheckFaceDirection(bool readInput = true, bool reverse = false)
    {
        if (!InputController.Instance || !readInput)
        {
            faceDirection = -(int)transform.localScale.x;
            return;
        }

        int reverseDirection = reverse ? -1 : 1;

        switch ((int)InputController.Instance.InputDirection.x)
        {
            //case 0: faceDirection = -(int)transform.localScale.x; break;
            case 0: transform.localScale = new Vector3(-faceDirection, 1, 1); ; break;
            case 1: faceDirection = reverseDirection; break;
            case -1: faceDirection = -reverseDirection; break;
            default: break;
        }
        transform.localScale = new Vector3(-faceDirection, 1, 1);
    }

    #endregion 用户输入


    void MoveLadder(int direction)
    {
        rb.velocity = Vector2.up * direction * parameter.ladderSpeed * Time.fixedDeltaTime;
    }

    void StopMoveLadder()
    {
        SetVelocityZero();
    }

    bool CheckLadderEdge(int direction, float playerY)
    {
        if (currentLadder.OnLadderTop(playerY) && direction == 1)
        {
            // 给角色一个向上的力并进入default
            rb.velocity = Vector2.up * leaveLadderSpeed * Time.fixedDeltaTime;
            //Debug.Log("rb.velocity: " + rb.velocity.x + ", " + rb.velocity.y);
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        else if (currentLadder.OnLadderBottom(playerY) && direction == -1)
        {
            // 进入default
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }

    bool CheckDoRush() // 输入或预输入后检测是否执行
    {
        //Debug.Log("rush 1");
        if (IsMortis && !unlockRushMts) return false;
        if (!IsMortis && (!unlockRushMtm
            || physicsCheck.IsInWater || (!physicsCheck.IsOnGround && !isFloating))) return false;
        //Debug.Log("rush 2");

        if (!canRush) return false;

        if (!cdRushOver) return false;

        //Debug.Log("rush 3");
        // 进入rush
        SwitchSuperState(e_PlayerSuperStateType.Default);
        SwitchState(e_PlayerStateType.Rush);
        return true;
    }

    void MoveFloat(float inputX, float inputY)
    {
        Vector2 targetV = Vector2.right * inputX * parameter.floatSpeed * Time.fixedDeltaTime
            + Vector2.up * inputY * parameter.floatSpeed * Time.fixedDeltaTime;
        rb.velocity = Vector2.Lerp(rb.velocity, targetV, coef_floatShift);
        /*
        float x = 0, y = 0;
        switch (inputX)
        {
            case 0: x = ShiftFloat(rb.velocity.x, 0, coef_floatShiftStop);break;
            case 1:
            case -1: x = ShiftFloat(rb.velocity.x, inputX * floatSpeed * Time.fixedDeltaTime, coef_floatShiftStart); break;
            default:break;
        }
        switch (inputY)
        {
            case 0: y = ShiftFloat(rb.velocity.y, 0, coef_floatShiftStop); break;
            case 1:
            case -1: y = ShiftFloat(rb.velocity.y, inputY * floatSpeed * Time.fixedDeltaTime, coef_floatShiftStart); break;
            default: break;
        }

        rb.velocity = Vector2.right * x + Vector2.up * y;
        */
    }

    public void MoveNormal(bool air = false)
    {
        if (air)
        {
            rb.velocity = Vector2.right * moveSpeed * Time.fixedDeltaTime * faceDirection
                + Vector2.up * rb.velocity.y;
        }
        else
        {
            rb.velocity = physicsCheck.SlopeDirection * faceDirection * (physicsCheck.IsInWater ? parameter.swimSpeed : moveSpeed) * Time.fixedDeltaTime;
        }
    }

    void StopMoveNormal(bool air = false)
    {
        if (air)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
        else
        {
            SetVelocityZero();
        }
    }
    void MoveDefend()
    {
        rb.velocity = physicsCheck.SlopeDirection * faceDirection * parameter.defendMoveSpeed * Time.fixedDeltaTime;
    }

    void JumpNormal()
    {
        jumpNormalForceDuration += Time.fixedDeltaTime;

        if (jumpNormalForceDuration < _jumpNormalForceDuration)
        {
            if (jumpNormalForceDuration > jumpNormalIgnoreDuration + jumpNormalStrongDuration)
            {
                /* 逐渐减弱 */
                coef_jumpNormalForceStrong -= (_coef_jumpNormalForceStrong - 1) / (_jumpNormalForceDuration - jumpNormalStrongDuration - jumpNormalIgnoreDuration) * Time.fixedDeltaTime;

                /*
                rb.velocity = new Vector2(rb.velocity.x, jumpNormalForce * Time.fixedDeltaTime *
                    (1 + (_coef_jumpNormalForceStrong - 1) * (_jumpNormalForceDuration - jumpNormalForceDuration) / _jumpNormalForceDuration));*/
            }
            else if (jumpNormalForceDuration > jumpNormalIgnoreDuration)
            {
                /* 逐渐加强 */
                coef_jumpNormalForceStrong += (_coef_jumpNormalForceStrong - 1) / jumpNormalStrongDuration * Time.fixedDeltaTime;
            }
            rb.velocity = new Vector2(rb.velocity.x, jumpNormalForce * Time.fixedDeltaTime * coef_jumpNormalForceStrong);
        }
        else
        {
            jumpNormalPress = false;
        }
    }

    void JumpAir()
    {
        rb.velocity = new Vector2(rb.velocity.x, parameter.doubleJumpSpeed * Time.fixedDeltaTime);
        playJumpAirAnimation = true;
    }

    void JumpDown()
    {
        Physics2D.IgnoreCollision(physicsCheck.CurrentPlatform, col);
        ignorePlatforms.Add(physicsCheck.CurrentPlatform);
    }

    void SwitchInteract()
    {
        if (interactables.Count < 2) return;

        /* 显示互动提示、物品突出 */
        currentInteractable.SetHighLine(false);
        currentInteractableIndex = currentInteractableIndex == 0 ? interactables.Count - 1 : currentInteractableIndex - 1;
        currentInteractable = interactables[currentInteractableIndex];
        currentInteractable.SetHighLine();
    }



    /* ————————————————————————————————
     * ————————————————————————————————
     * ———————————————————————————————— */

    public bool CheckUseItemEnd()
    {
        SetVelocityZero();

        if (EquipItem.Instance.IsAnimationEnd())
        {
            //EquipItem.Instance.OnUse();

            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }

    public void WallSlide()
    {
        rb.velocity = Vector2.down * parameter.slideWallSpeed * Time.fixedDeltaTime;
    }

    public void ReverseFaceDirection()
    {
        transform.localScale = new Vector3(-transform.localScale.x, 1, 1);
        CheckFaceDirection(false);
    }

    public void JumpWallHorizontal()
    {
        if (hurt.IsKnocked || canNotMove) return;
        rb.velocity = Vector2.right * faceDirection * parameter.jumpWallSpeed * Time.fixedDeltaTime + Vector2.up * rb.velocity.y;
    }

    public bool CheckExitJumpWall()
    {
        CustomTimer(ref jumpWallTimeCounter, parameter.jumpWallTime);
        if (jumpWallTimeCounter >= parameter.jumpWallTime)
        {
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }

    public bool CheckFromWall()
    {
        return lastState == e_PlayerStateType.Wall;
    }

    public void GetLadderPosition()
    {
        float x, y;
        float playerY = transform.position.y;
        x = currentLadder.CenterX;
        y = currentLadder.OnLadderTop(playerY) ? currentLadder.Top : currentLadder.OnLadderBottom(playerY) ? currentLadder.Bottom : playerY;
        ladderPos = new Vector2(x, y);
    }

    public void CheckMoveToLadderFaceDirection()
    {
        transform.localScale = new Vector3(transform.position.x < ladderPos.x ? -1 : 1, 1, 1);
        CheckFaceDirection(false);
    }

    public void FaceTo(Vector3 pos)
    {
        transform.localScale = new Vector3(pos.x > transform.position.x ? -1 : 1, 1, 1);
        CheckFaceDirection(false);
    }

    public bool MoveTo(Vector3 pos, bool onlyX = true)
    {
        pos = onlyX ? new Vector3(pos.x, transform.position.y, 0) : pos;
        transform.position = Vector2.MoveTowards(transform.position, pos, moveToLadderSpeed * Time.fixedDeltaTime);

        /* 到达目标点 */
        if (PlayerCloseTo(pos, 0.05f))
        {
            return true;
        }
        else return false;
    }

    public bool PlayerCloseTo(Vector3 pos, float distance)
    {
        return Vector2.Distance(transform.position, pos) < distance;
    }

    public void MoveToLadder()
    {
        //transform.position = Vector3.Lerp(transform.position, ladderPos,  GetAnimationLength());
        transform.position = Vector2.MoveTowards(transform.position, ladderPos, moveToLadderSpeed * Time.fixedDeltaTime);
    }
    public void ResetLadderCanInteract()
    {
        currentLadder.TriggerCanInteract(true);
    }

    public void CheckMoveToZiplineFaceDirection()
    {
        transform.localScale = new Vector3(-currentZipline.GetDirection(), 1, 1);
        CheckFaceDirection(false);
    }
    public void MoveToZipline()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentZipline.GetStartPos(), moveToLadderSpeed * Time.fixedDeltaTime);
    }

    public void MoveZipline()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentZipline.GetEndPos(), parameter.ziplineSpeed * Time.fixedDeltaTime);
    }


    public bool CheckZiplineEdge()
    {
        if (currentZipline.OnZiplineEnd(transform.position.x))
        {
            // 给角色一个向前的力并进入default (未完成）
            rb.AddForce(Vector2.right * currentZipline.GetDirection() * leaveZiplineForce);
            //rb.velocity = Vector2.right * leaveZiplineSpeed * Time.fixedDeltaTime;
            //Debug.Log("rb.velocity: " + rb.velocity.x + ", " + rb.velocity.y);
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }
    public void ResetZiplineCanInteract()
    {
        currentZipline.TriggerCanInteract(true);
    }
    public bool CheckFloat(bool jump = false)
    {
        if (!isFloating) return false;

        if (!jump || (jump && rb.velocity.y < fallToFloat))
        {
            SwitchState(e_PlayerStateType.Float);
            return true;
        }

        if ((physicsCheck.IsOnGround && rb.velocity.y <= 0.1f))
        {
            SwitchState(e_PlayerStateType.Float);
            return true;
        }
        return false;
    }
    public void SetFloatTrue()
    {
        isFloating = true;
    }
    public void SetFloatFalse()
    {
        isFloating = false;
        ResetPlayerLayer();
    }

    public void SetIsInAirflowTrue()
    {
        physicsCheck.IsInAirflow = true;
    }

    public void SetIsInAirflowFalse()
    {
        physicsCheck.IsInAirflow = false;
    }


    public void ResetRushDirection()
    {
        rushDirection = Vector2.zero;
    }
    public void CheckRushDirection(bool fromWall = false)
    {
        if (!IsMortis) return;
        rushDirection = Vector2.right * InputController.Instance.InputDirection.x;
        //Debug.Log("fromwall = " + fromWall.ToString());
        //Debug.Log("rushDrct = " + rushDirection + ", faceDirection = " + faceDirection);
        if (fromWall && rushDirection == Vector2.right * faceDirection) rushDirection = Vector2.left * faceDirection;
    }
    public void CheckRushCD()  // rush cd 冷却
    {
        CustomTimer(ref cdRush, parameter.rushInterval, ref cdRushOver);
    }

    public bool CheckRushOver()
    {
        if (!IsMortis && physicsCheck.IsInTunnel) return false;

        if (IsAnimationEnd("rush"))
        {
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }
    /*
    public bool CheckRushDuration()  // rush计时
    {
        CustomTimer(ref rushDuration, _rushDuration);
        if (rushDuration >= _rushDuration)
        {
            SwitchState(EPlayerStateType.Default);
            return true;
        }

        return false;
    }*/

    public void SetSlideCollision(bool toSlide = true)
    {
        SetBoxCol(col, toSlide);
        SetBoxCol(hurt.GetComponent<BoxCollider2D>(), toSlide);

        void SetBoxCol(BoxCollider2D boxCol, bool toSlide)
        {
            if (toSlide)
            {
                boxCol.offset = new Vector2(boxCol.offset.x, boxCol.offset.y - boxCol.size.y / 4);
                boxCol.size = new Vector2(boxCol.size.x, boxCol.size.y / 2);
            }
            else
            {
                boxCol.offset = new Vector2(boxCol.offset.x, boxCol.offset.y + boxCol.size.y / 2);
                boxCol.size = new Vector2(boxCol.size.x, boxCol.size.y * 2);
            }
        }
    }

    public void Rush()
    {
        if (rushDirection != Vector2.zero && (Vector2.Angle(rushDirection, physicsCheck.slopeNormal) < 90.1
            || !physicsCheck.IsOnGround))
        {
            rb.velocity = rushDirection * rushSpeed * Time.fixedDeltaTime;
        }
        else if (physicsCheck.IsOnSlope)
        {
            rb.velocity = rushSpeed * Time.fixedDeltaTime * faceDirection * physicsCheck.SlopeDirection;
        }
        else
        {
            rb.velocity = rushSpeed * Time.fixedDeltaTime * faceDirection * Vector2.right;
        }
    }

    public void CheckCanInteract()  // 在非触地的可互动状态中执行
    {
        if (inSuperState) return;
        if (!currentInteractable) return;
        SetCanInteract(!currentInteractable.CanOnlyGround);
    }

    public void SetCanInteract(bool can) // 进入 触地状态/不可互动状态 时执行
    {
        canInteract = can;

        //InteractMark.GetComponent<Animator>().SetBool("lock", !can);
        UIInteractMark.Instance.SetLock(!can);
    }
    public bool CheckCoyoteTime()
    {
        CustomTimer(ref coyoteTimeCounter, coyoteTime, ref coyoteTimeOver);
        if (!coyoteTimeOver)
        {
            return CheckJumpNormal();
        }
        else return false;
    }

    public void ResetCoyoteTime()
    {
        coyoteTimeCounter = 0;
        coyoteTimeOver = false;
    }

    public void SetCoyoteTimeOver() // 进入非air的其他状态时执行
    {
        coyoteTimeOver = true;
    }


    public void CheckClearIgnorePlatforms()
    {
        if (ignorePlatforms.Count == 0) return;

        if (rb.velocity.y > 0)
        {
            foreach (var platform in ignorePlatforms)
            {
                if (platform != null) Physics2D.IgnoreCollision(platform, col, false);
            }
            ignorePlatforms.Clear();
        }
    }


    public void AddExecuteArea(ExecuteArea obj)
    {
        if (currentExecuteArea)
        {
            currentExecuteArea.SetExecuteActive(false);
        }

        executeAreas.Add(obj);
        currentExecuteArea = obj;

        /* 显示处决提示 */
        currentExecuteArea.SetExecuteActive(true);
    }

    public void DeleteExecuteArea(ExecuteArea obj)
    {
        obj.SetExecuteActive(false);
        executeAreas.Remove(obj);

        currentExecuteArea = executeAreas.Count > 0 ? executeAreas[executeAreas.Count - 1] : null;
        if (currentExecuteArea) currentExecuteArea.SetExecuteActive(true);
    }


    public void ResetExecuteAreas()
    {
        if (currentInteractable) currentExecuteArea.SetExecuteActive(false);

        executeAreas.Clear();
        currentExecuteArea = null;
    }

    public void AddInteractable(Interactable obj)
    {
        if (currentInteractable)
        {
            currentInteractable.SetHighLine(false);
        }

        interactables.Add(obj);
        currentInteractable = obj;
        currentInteractableIndex = interactables.Count - 1;

        /* 显示互动提示、物品突出 */
        UIInteractMark.Instance.Show(currentInteractable.type);
        currentInteractable.SetHighLine();
    }

    public void DeleteInteractable(Interactable obj)
    {
        currentInteractable.SetHighLine(false);
        interactables.Remove(obj);

        currentInteractable = interactables.Count > 0 ? interactables[interactables.Count - 1] : null;
        if (currentInteractable)
        {
            //SetInteractMark();
            currentInteractable.SetHighLine();
        }
        else
        {
            UIInteractMark.Instance.Exit();
        }
    }

    public void ResetInteractables()
    {
        UIInteractMark.Instance.Exit();
        if (currentInteractable) currentInteractable.SetHighLine(false);

        interactables.Clear();
        currentInteractable = null;
    }


    public void SetCurrentInteracting(Interactable interactable)
    {
        CurrentInteracting = interactable;
        //Debug.Log(CurrentInteracting.name);
    }

    public void ResetCurrentInteracting()
    {
        CurrentInteracting = null;
    }

    public void SetCurrentLadder(Ladder ladder)
    {
        currentLadder = ladder;
    }
    public void ResetCurrentLadder()
    {
        currentLadder = null;
    }
    public void SetCurrentZipline(Zipline zipline)
    {
        currentZipline = zipline;
    }
    public void ResetCurrentZipline()
    {
        currentZipline = null;
    }


    public void SetGravity()
    {
        if (attackGravity < 999) return;

        if (physicsCheck.IsOnSlope)
        {
            rb.gravityScale = 0;
        }
        else if (rb.velocity.y > 0)
        {
            rb.gravityScale = parameter.normalGravity;
        }
        else
        {
            rb.gravityScale = parameter.fallGravity;
        }
    }
    public void SetGravityCollapsed()
    {
        if (isFloating)
        {
            rb.gravityScale = 0;
        }
        else if (rb.velocity.y > 0)
        {
            rb.gravityScale = parameter.normalGravity;
        }
        else
        {
            rb.gravityScale = parameter.fallGravity;
        }
    }
    public void SetGravityDefend()
    {
        if (physicsCheck.IsOnSlope && !hurt.IsKnocked)
        {
            rb.gravityScale = 0;
            //SetVelocityZero();
        }
        else
        {
            rb.gravityScale = parameter.fallGravity;
            //if (!hurt.IsKnocked) SetVelocityZero(true, false);
        }
    }
    public void SetGravityAttack()
    {
        /*if (attackGravity < 998f)
        {
            rb.gravityScale = attackGravity;
            return;
        }*/

        if (isFloating) return;

        SetGravity();
        if (physicsCheck.IsOnSlope)
        {
            rb.gravityScale = 0;
        }
        else if (rb.velocity.y > 0)
        {
            rb.gravityScale = parameter.normalGravity;
        }
        else
        {
            rb.gravityScale = parameter.fallGravity;
        }
    }
    public void SetGravity(float g)
    {
        rb.gravityScale = g;
    }
    public void SetAttackGravity(float g)
    {
        attackGravity = g;
    }
    public void ResetAttackGravity()
    {
        attackGravity = 999f;
    }

    public void SetPlayerLayerIgnore()
    {
        gameObject.layer = 0;
    }

    public void ResetPlayerLayer()
    {
        gameObject.layer = isFloating ? 11 : 9;
    }

    public void CheckMaxVelocityVertical()
    {
        if (rb.velocity.y < -maxVelocityVertical)
        {
            rb.velocity = new Vector2(rb.velocity.x, -maxVelocityVertical);
        }
    }

    public void SetVelocityZero(bool setX = true, bool setY = true)
    {
        if (setX && setY) rb.velocity = Vector2.zero;
        else if (setX) rb.velocity = Vector2.up * rb.velocity.y;
        else if (setY) rb.velocity = Vector2.right * rb.velocity.x;
    }

    /* 动画事件 */
    public void SetAttackVelocityX(float x)
    {
        attackVeloctyX = x;
    }
    public void SetAttackVelocityY(float y)
    {
        attackVeloctyY = y;
    }
    public void ResetAttackVelocity()
    {
        attackVeloctyX = 999;
        attackVeloctyY = 999;
    }
    public void SetVelocityEnterAttack()
    {
        if (!lastState.Equals(e_PlayerStateType.Air))
        {
            SetVelocityZero(true);
        }
    }
    public void SetVelocityAttack()
    {
        rb.velocity = ((physicsCheck.IsOnSlope && !isFloating) ? physicsCheck.SlopeDirection : Vector2.right) * faceDirection
            * (attackVeloctyX > 998 ? rb.velocity.x : attackVeloctyX)
            + Vector2.up * (attackVeloctyY > 998 ? (physicsCheck.IsOnSlope ? 0 : rb.velocity.y) : attackVeloctyY);
    }
    public void CheckVelocityAttackFloat()
    {
        if (!isFloating) return;

        if (attackVeloctyY > 998 && (lastState.Equals(e_PlayerStateType.Air) ? rb.velocity.y < fallToFloat : Mathf.Abs(rb.velocity.y) > 0.1f))
        {
            SetGravity(0);
            SetVelocityZero(false, true);
        }
        if (attackVeloctyX > 998 && Mathf.Abs(rb.velocity.x) > 0.1f)
        {
            SetVelocityZero(true, false);
        }
    }

    public void SetFreezePos(bool freeze = true)
    {
        rb.constraints = freeze ? RigidbodyConstraints2D.FreezeAll : RigidbodyConstraints2D.FreezeRotation;
        SetVelocityZero();
    }

    public void ResetCanJumpAir()
    {
        canJumpAir = true;
    }

    public void ResetRushTimer()
    {
        cdRush = 0;
        cdRushOver = false;
        //rushDuration = 0;
        canRush = false;
    }

    public void ResetCanRush()
    {
        canRush = true;
    }



    public bool CheckLeaveGround()
    {
        if (!physicsCheck.IsOnGround)
        {
            SwitchState(e_PlayerStateType.Air);
            return true;
        }
        return false;
    }

    public bool CheckLand()
    {
        if (isFloating) return false;

        //Debug.Log("Check Land velocity.y = " + rb.velocity.y);
        if (physicsCheck.IsOnSlope || physicsCheck.IsOnGround && rb.velocity.y <= 0.01f)
        {
            //SetVelocityVerticalZero();
            SwitchState(e_PlayerStateType.Ground);
            return true;
        }
        return false;
    }

    public bool CheckAttackOver()
    {
        if (attackEnd)
        {
            RescueReInput();
            if (!CheckRush()) SwitchState(e_PlayerStateType.Default);
            return true;
        }
        else return false;
    }
    public bool CheckSuperAttackOver()
    {
        if (attackEnd)
        {
            RescueReInput();
            CheckRush();
            SwitchSuperState(e_PlayerSuperStateType.Default);
            return true;
        }
        else return false;
    }
    public void SetAttackEndTrue(bool end = true)
    {
        attackEnd = end;
    }
    public bool IsOnGround()
    {
        return physicsCheck.IsOnGround;
    }
    public bool CanAttackGround()
    {
        return physicsCheck.IsOnGround || isFloating;
    }
    public bool CanAttackAir()
    {
        return !physicsCheck.IsOnGround || isFloating;
    }

    public void EnterDying()
    {
        Debug.Log("进入濒死状态");
        IsDying = true;

        /* 自动切换 mts */
        if (!IsMortis)
        {
            AltChar(2);
        }
    }
    public void ExitDying()
    {
        Debug.Log("脱离濒死状态");
        IsDying = false;

        /* UI */

    }
    void CheckDied()
    {

    }
    public bool GetCanNotMove()
    {
        return canNotMove;
    }
    public void SetCanNotMove(Vector2 force, float gravity = 999, float time = 0f)
    {
        if (time == 0f) time = defaultCanNotMoveTime;

        if (gravity != 999f) SetGravity(gravity);
        else SetGravity();

        canNotMoveTimeCounter = time;
        canNotMove = true;
        SetVelocityZero();
        force = faceDirection == -1 ? new Vector2(-force.x, force.y) : force;
        rb.AddForce(force);
    }
    void CheckCanNotMoveTime()
    {
        if (canNotMoveTimeCounter < 0) return;
        canNotMoveTimeCounter -= Time.fixedDeltaTime;
        if (canNotMoveTimeCounter < 0)
        {
            canNotMove = false;

            if (PlayerLifeController.Instance.IsDead)
            {
                SetGravity(0);
                SetVelocityZero();
            }
            else
            {
                SetGravity();
                SetVelocityZero(true, false);
            }
        }
    }


    #region 动画

    void CheckAnimator()
    {
        animator.runtimeAnimatorController = IsMortis ? mortisAnimator : mutsumiAnimator;
    }
    public void CheckMoveAnimation()
    {
        if (InputController.Instance.InputDirection.x == 0)
        {
            PlayIdleAnimation();
        }
        else
        {
            PlayMoveAnimation();
        }
    }

    public void CheckAirAnimation()
    {
        if (playJumpAirAnimation)
        {
            PlayJumpAirAnimation();
            playJumpAirAnimation = false;
            return;
        }

        if (IsPlayingAnimation("jump2") && !IsAnimationEnd()) return;

        if (isFloating)
        {
            PlayFloatAnimation();
            return;
        }
        if (physicsCheck.IsInAirflow)
        {
            PlayFloatAnimation();
            return;
        }

        if (rb.velocity.y > 0)
        {
            PlayJumpNormalAnimation();
        }
        else
        {
            PlayFallAnimation();
        }
    }

    public void CheckMoveToLadderAnimation()
    {
        if (ladderPos.y < transform.position.y)
        {
            PlayLadderTopDownAnimation();
        }
        else
        {
            PlayLadderBottomUpAnimation();
        }
    }

    public void CheckLadderAnimation()
    {
        if (InputController.Instance.InputDirection.y == 0)
        {
            PlayLadderIdleAnimation();
        }
        else
        {
            PlayLadderMoveAnimation();
        }
    }

    public void CheckFloatAnimation()
    {
        PlayFloatAnimation();
    }

    public void PlayAnimation(string name)
    {
        animator.Play(name);
    }
    public void PlayChatAnimation(string name)
    {
        animator.Play("c_" + name);
    }

    public void PlayIdleAnimation()
    {
        if (physicsCheck.IsInWater) animator.Play("swimIdle");
        else animator.Play("idle");
    }

    public void PlayMoveAnimation()
    {
        if (physicsCheck.IsInWater) animator.Play("swimMove");
        else animator.Play("move");
    }

    public void PlayJumpNormalAnimation()
    {
        animator.Play("jump1");
    }
    void PlayFallAnimation()
    {
        animator.Play("fall");
    }
    void PlayJumpAirAnimation()
    {
        animator.Play("jump2");
    }
    public void PlayRushAnimation()
    {
        animator.Play("rush");
    }

    void PlayLadderBottomUpAnimation()
    {
        animator.Play("ladder_bottomup");
    }
    void PlayLadderTopDownAnimation()
    {
        animator.Play("ladder_topdown");
    }
    void PlayLadderIdleAnimation()
    {
        animator.Play("ladder_idle");
    }
    void PlayLadderMoveAnimation()
    {
        animator.Play("ladder_move");
    }
    public void PlayGetOnZiplineAnimation()
    {
        animator.Play("cliff");
    }
    public void PlayZipLineMoveAnimation()
    {
        animator.Play("zipline");
    }
    public void PlayCollectItemAnimation()
    {
        animator.Play("collectItem");
    }
    public void PlayEnterRestAnimation()
    {
        animator.Play("enterRest");
    }
    public void PlayExitRestAnimation()
    {
        animator.Play("exitRest");
    }
    public void PlayCheckAnimation(bool isSide)
    {
        if (isSide) animator.Play("interactSide");
        else animator.Play("interactBg");
    }
    public bool IsCheckAnimationEnd(bool isSide)
    {
        if (isSide) return IsAnimationEnd("interactSide");
        else return IsAnimationEnd("interactBg");
    }
    void PlayFloatAnimation()
    {
        animator.Play("float");
    }
    public void PlayHurtAnimation()
    {
        animator.Play("hurt");
        EquipItem.Instance.PlayHurtAnimation();
        EquipMagic.Instance.PlayHurtAnimation();
        EquipWeapon.Instance.PlayHurtAnimation();
    }
    public void PlayCollapsedAnimation()
    {
        animator.Play("collapsed");
    }
    public void PlayDeadAnimation()
    {
        animator.Play("dead");
    }
    public void PlayWakeUpAnimation()
    {
        animator.Play("wake_up");
    }
    public void PlayWallSlideAnimation()
    {
        animator.Play("wall");
    }
    public void EnableSpriteRenderer(bool enabled = true)
    {
        //Debug.LogWarning($"EnableSpriteRenderer {enabled}");
        spriteRenderer.enabled = enabled;
    }


    bool IsPlayingJumpAirAnimation()
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName("jump2");
    }
    public bool IsPlayingAnimation(string name)
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name);
    }

    public bool IsAnimationEnd()
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
    public bool IsAnimationEnd(string name)
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name) && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
    float GetAnimationLength()
    {
        return animator.GetCurrentAnimatorStateInfo(0).length;
    }

    /*public void OverrideAnimator(string name, AnimationClip clip)
    {
        overrideController[name] = clip;
        animator.runtimeAnimatorController = overrideController;
    }*/

    #endregion

    public void AltChar(int type = 0)  // type: 0-自动, 1-mtm, 2-mts
    {
        if (type == 0 && IsDying) return;

        Debug.Log("切换角色");
        IsMortis = type == 0 ? !IsMortis : type == 1 ? false : true;

        /* 切换动画器 */
        CheckAnimator();

        /* 切换武器 */
        EquipWeapon.Instance.SwitchWeaponByChar();
    }
    public void SetAltInvulnerable()
    {
        SetInvulnerable(parameter.altInvulnerableTime);
    }
    public void SetParrySuccessInvulnerable()
    {
        SetInvulnerable(parameter.parrySuccessInvulnerableTime);
    }

    public void CheckAltCD()  // alt char cd 冷却
    {
        CustomTimer(ref cdAlt, parameter.altInterval, ref cdAltOver);
    }
    public void ResetAltTimer()
    {
        cdAlt = 0;
        cdAltOver = false;
    }
    public bool CheckHurtAll(bool canRecoil = true, bool canCollapse = true)
    {
        CheckHurt();
        CheckKnockedBack(canRecoil);
        return CheckCollapsed(canCollapse);
    }

    public void CheckHurt()
    {
        if (hurt.IsHurt)
        {
            hurt.IsHurt = false;
            // 播放动画
            PlayHurtAnimation();
            fXController[e_FXType.blood_red_1].Play();
        }
    }
    public void CheckKnockedBack(bool knocked = true)
    {
        if (hurt.DoKnocked)
        {
            hurt.DoKnocked = false;
            if (!PlayerLifeController.Instance.IsDead && (knocked || hurt.IsCollapsed || hurt.IsDefendCollapsed))
            {
                SetVelocityZero();
                rb.AddForce(hurt.GetKnockForce());
            }
            else
            {
                hurt.IsKnocked = false;
            }
            hurt.ResetKnockForce();
        }
    }
    public bool CheckCollapsed(bool collapsed = true)
    {
        if (!collapsed)
        {
            hurt.IsDefendCollapsed = false;
            hurt.IsCollapsed = false;
            return false;
        }

        if (hurt.IsCollapsed)
        {
            hurt.IsCollapsed = false;

            if (!PlayerLifeController.Instance.IsDead)
            {
                SwitchSuperState(e_PlayerSuperStateType.Default);
                SwitchState(e_PlayerStateType.Collapsed);
                return true;
            }
        }
        return false;
    }

    public void CheckCollapsedVelocity()
    {
        if (!hurt.IsKnocked)
        {
            if (isFloating) MoveFloat(0, 0);
            else SetVelocityZero(true, false);
        }
    }
    public bool CheckCollapsedOver()
    {
        if (IsAnimationEnd())
        {
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }
    public bool CheckDead()
    {
        if (!PlayerLifeController.Instance.IsDead) return false;

        hurt.IsCollapsed = false;
        hurt.DoKnocked = false;
        hurt.IsKnocked = false;
        hurt.ResetKnockForce();

        SwitchSuperState(e_PlayerSuperStateType.Default);
        SwitchState(e_PlayerStateType.Dead);
        return true;
    }
    public void CheckDeadVelocity()
    {
        if (!canNotMove && !hurt.IsKnocked)
        {
            SetVelocityZero(true);
        }
    }
    public bool CheckDeadOver()
    {
        if (PlayerLifeController.Instance.IsDead) return false;

        //SwitchSuperState(e_PlayerSuperStateType.Default);
        SwitchState(e_PlayerStateType.WakeUp);
        return true;
    }
    public bool CheckAnimationEndToDefault(string name)
    {
        if (IsAnimationEnd(name))
        {
            Debug.LogWarning("CheckAnimationEndToDefault");
            SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }

    public void RecoverPoiseFromCollapsed()
    {
        hurt.RecoverPoiseFromCollapsed();
    }

    public void SetInvulnerable(float time = 0)
    {
        hurt.SetInvulnerable(time);
    }
    public void SetInvulnerableFalse()
    {
        hurt.SetInvulnerableFalse();
    }

    void CustomTimer(ref float timer, float duration)
    {
        if (timer >= duration) return;
        timer += Time.deltaTime;
    }
    void CustomTimer(ref float timer, float duration, ref bool isOver)
    {
        if (isOver) return;

        timer += Time.deltaTime;
        if (timer >= duration)
        {
            isOver = true;
        }
    }

    public void SetPlayerTransformParent()
    {
        if (physicsCheck.CurrentElevator != null)
        {
            transform.parent = physicsCheck.CurrentElevator;
        }
        else
        {
            transform.parent = originParent;
        }
    }
    public void ClearCurrentElevator()
    {
        physicsCheck.ClearCurrentElevator();
    }

    public void ResetOnRest()
    {
        /* 重置玩家状态 */
        PlayerLifeController.Instance.ResetLifeState();
        UIDustController.Instance.ResetDust();

        EquipMagic.Instance.UpdateHasEnoughDust();
        EquipWeapon.Instance.UpdateHasEnoughDust();
    }

    public void Test()
    {
        Debug.Log("Test >>> Exit Float");
        SetFloatFalse();
        SwitchState(e_PlayerStateType.Default);

        EquipWeapon.Instance.UpdateHasEnoughDust();
    }
}
