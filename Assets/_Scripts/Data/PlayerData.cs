using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerData
{
    public string Name;
    public bool Usable;

    /* 背包 */
    public List<PlayerItem> PlayerItems;

    /* 装备 */
    public PlayerItem[] EquipCharms;
    public PlayerItem[] EquipItems;
    public PlayerItem[] EquipMagics;


    /* 养成属性 */
    public float MaxHp;
    public float MaxDust;
    public float InitDust;

    /* 状态 */
    public bool IsMortis; //
    public float CurrentHp;
    public float CurrentFloatHp;
    public float CurrentDust;
    public int CurrentSceneIndex;
    public Vector3 CurrentPosition;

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

    /* UI */
    public int CurrentMenuToggleIndex;

    public PlayerData(string name)
    {
        Name = name;
        Usable = true;

        EquipCharms = new PlayerItem[4];
        EquipItems = new PlayerItem[4];
        EquipMagics = new PlayerItem[4];


        MaxHp = 100;
        MaxDust = 3;
        InitDust = 0;

        IsMortis = false;
        CurrentHp = MaxHp;
        CurrentFloatHp = MaxHp;
        CurrentDust = InitDust;
        CurrentSceneIndex = 3;
        CurrentPosition = new Vector3(-18.35f, -3.85f, 0);

        UnlockJumpAir = true;
        UnlockRushMtm = true;
        UnlockRushMts = true;
        UnlockWallSlide = true;

        MtsIndex = 0;
        MtmIndex = 0;
        UnlockWeapons = new bool[] { true, true, true, false };
        UnlockWeaponSkills_2001 = new bool[] { false, false, false };
        UnlockWeaponSkills_2002 = new bool[] { false, true, false };
        UnlockWeaponSkills_2004 = new bool[] { true, true, true };

        CurrentMenuToggleIndex = 0;
    }
}
