using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerData
{
    public string Name;
    public bool Usable;

    /* ±³°ü */
    public List<PlayerItem> PlayerItems;

    /* ×°±¸ */
    public PlayerItem[] EquipCharms;
    public PlayerItem[] EquipItems;
    public PlayerItem[] EquipMagics;

    /* UI */
    public int CurrentMenuToggleIndex;

    public PlayerData(string name)
    {
        Name = name;
        Usable = true;

        EquipCharms = new PlayerItem[4];
        EquipItems = new PlayerItem[4];
        EquipMagics = new PlayerItem[4];
    }
}
