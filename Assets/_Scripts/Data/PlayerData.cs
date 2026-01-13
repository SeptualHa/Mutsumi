using cfg.mtm;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerData
{
    public string Name;
    public bool Usable;

    /* 状态 */
    /*public bool IsMortis; //
    public bool IsDying;
    public float CurrentHp;
    public float CurrentFloatHp;*/
    public float CurrentDust;
    public int CurrentSceneIndex;
    public Vector3 CurrentPosition;
    public int CurrentFaceDirection;
    public int CurrentCameraBorderIndex;
    public int CurrentCameraFollowIndex;

    /* 背包 */
    public List<PlayerItem> PlayerItems;
    public List<int> LockedMagics;

    /* 装备 */
    public PlayerItem[] EquipCharms;
    public PlayerItem[] EquipItems;
    public PlayerItem[] EquipMagics;


    /* 养成属性 */
    public float MaxHp;
    public float MaxDust;
    public float InitDust;


    /* 能力 */
    public bool UnlockJumpAir;
    public bool UnlockRushMtm;
    public bool UnlockRushMts;
    public bool UnlockWallSlide;


    /* 当前武器、武器解锁、武器技能解锁 */
    public int MtsIndex;
    public int MtmIndex;
    public bool[] UnlockWeapons;
    public bool[] UnlockWeaponSkills_2001 = new bool[3];
    public bool[] UnlockWeaponSkills_2002 = new bool[3];
    public bool[] UnlockWeaponSkills_2004 = new bool[3];

    /* 跟随剧情等解锁 */
    public bool UnlockGuitar;
    public bool UnlockMts;
    public bool MtmSleep;
    public bool MtsSleep;
    public bool UnlockMenu;
    public bool UnlockEquip;
    public bool UnlockMagic;

    /* NPC状态 */
    public NPCState[] NPCStates;

    /* UI */
    //public int CurrentMenuToggleIndex;

    public PlayerData(string name)
    {
        /*IsMortis = false;
        IsDying = false;
        CurrentHp = MaxHp;
        CurrentFloatHp = MaxHp;*/
        CurrentDust = InitDust;
        CurrentSceneIndex = 3;
        CurrentPosition = new Vector3(-20.53f, -17.29f, 0);
        CurrentFaceDirection = -1;
        CurrentCameraBorderIndex = 1;
        CurrentCameraFollowIndex = 0;

        Name = name;
        Usable = true;

        EquipCharms = new PlayerItem[4];
        EquipItems = new PlayerItem[4];
        EquipMagics = new PlayerItem[4];

        MaxHp = 20;
        MaxDust = 3;
        InitDust = 2;

        UnlockJumpAir = true;
        UnlockRushMtm = true;
        UnlockRushMts = true;
        UnlockWallSlide = true;

        MtsIndex = 0;
        MtmIndex = 0;
        UnlockWeapons = new bool[] { true, false, true, false };
        UnlockWeaponSkills_2001 = new bool[] { false, false, false };
        UnlockWeaponSkills_2002 = new bool[] { false, true, false };
        UnlockWeaponSkills_2004 = new bool[] { true, true, true };

        UnlockGuitar = false;
        UnlockMts = false;
        MtmSleep = false;
        MtsSleep = false;
        UnlockMenu = false;
        UnlockEquip = false;
        UnlockMagic = false;

        NPCStates = new NPCState[]
            {
            new NPCState(1),
            new NPCState(2),
            new NPCState(3),
            new NPCState(4),
            new NPCState(5),
            new NPCState(6),
            new NPCState(7),
            new NPCState(8),
            new NPCState(9),

            new NPCState(10),
            new NPCState(11),
            };

        //CurrentMenuToggleIndex = 0;
    }
}
