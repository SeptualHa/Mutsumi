using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Prm_Mtm", menuName = "Mutsumi/Parameter/Mutsumi")]
public class MtmParameter : ScriptableObject
{
    [Header("重力")]
    public float normalGravity = 5f;
    public float fallGravity = 5.5f;

    [Header("Mutsumi")]
    public float mtmRunSpeed = 300f;
    public float mtmJumpSpeed = 300f;
    public float mtmRushSpeed = 700f;

    [Header("Mortis")]
    public float mtsRunSpeed = 350f;
    public float mtsJumpSpeed = 350f;
    public float mtsRushSpeed = 900f;

    [Header("通用")]
    public float rushInterval = 1f;
    public float altInterval = 0.3f;
    public float altInvulnerableTime = 0.3f;
    public float parrySuccessInvulnerableTime = 0.5f;
    public float altCharAttackTime = 1f;
    public float swimSpeed = 250f;
    public float doubleJumpSpeed = 750f;
    public float slideWallSpeed = 60f;
    public float jumpWallSpeed = 300f;
    public float jumpWallTime = 0.2f;
    public float xvModifier = 1f;
    public float executeModifier_1 = 1f;
    public float executeModifier_2 = 3f;
    public float executeGetDust_1 = 0.1f;
    public float executeGetDust_2 = 0.6f;
    public float lookVerticalDistance = 3f;

    /* 暂时不需要 */
    [Space]
    public float floatSpeed = 250f;
    public float ladderSpeed = 250f;
    public float ziplineSpeed = 10f;
    public float defendMoveSpeed = 50f;
}
