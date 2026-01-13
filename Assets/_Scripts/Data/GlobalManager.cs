using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalManager : MonoBehaviour
{
    public static GlobalManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        InitiateData();
    }
    void InitiateData()
    {
        //PlayerItems = PlayerDataManager.Instance.ActivePlayerData.PlayerItems;
    }
    void SaveData()
    {
        GameManager.Instance.TrySaveData(true);
    }


    public void CheckItemUnlock(int id)
    {
        CheckItemUnlockAbility(id);
        CheckItemUnlockEquip(id);
    }

    #region check unlock
    void CheckItemUnlockAbility(int id)
    {
        switch (id)
        {
            case 11001: UnlockGuitar(); break;
            case 11002: UnlockSword(); break;
            case 11005: UnlockMenu(); break;
            case 11007: UnlockMagic(); break;
            case 11010: UnlockMortis(); break;
            case 11041: UnlockGuitarAttackDown(); break;
            default: break;
        }

    }
    void CheckItemUnlockEquip(int id)
    {
        if (!PlayerDataManager.Instance.ActivePlayerData.UnlockEquip)
        {
            int type = id / 1000;
            if (type == 12 || type == 13 || type == 14)
            {
                UnlockEquip();
            }
        }
    }

    #endregion


    public void UnlockGuitar()
    {
        PlayerDataManager.Instance.ActivePlayerData.UnlockGuitar = true;
        SaveData();

        HardGuidePanelController.Instance.ShowHardGuide(11001);
    }

    public void UnlockMortis()
    {
        PlayerDataManager.Instance.ActivePlayerData.UnlockMts = true;
        UIPlayerHpController.Instance.CheckShowUI();
        SaveData();
    }

    public void UnlockMenu()
    {
        PlayerDataManager.Instance.ActivePlayerData.UnlockMenu = true;
        SaveData();

        HardGuidePanelController.Instance.ShowHardGuide(11005);
    }
    public void UnlockEquip()
    {
        PlayerDataManager.Instance.ActivePlayerData.UnlockEquip = true;
        UIItemController.Instance.CheckShowUI();
        SaveData();
    }
    public void UnlockMagic()
    {
        PlayerDataManager.Instance.ActivePlayerData.UnlockMagic = true;
        UIMagicController.Instance.CheckShowUI();
        SaveData();

        HardGuidePanelController.Instance.ShowHardGuide(11007);

        /* 延迟显示未解锁时已获得的魔法 */
        StartCoroutine(IEShowLockedMagics());

        IEnumerator IEShowLockedMagics()
        {
            yield return new WaitForSeconds(1);
            foreach (var id in PlayerDataManager.Instance.ActivePlayerData.LockedMagics)
            {
                UISidePrompt.Instance.TryShowNewPrompt(TableManager.tables.TbItem.Get(id).Name, "1");
            }
        }
    }

    public void UnlockSword()
    {
        PlayerDataManager.Instance.ActivePlayerData.UnlockWeapons[1] = true;
        SaveData();

        HardGuidePanelController.Instance.ShowHardGuide(11002);
    }
    public void UnlockGuitarAttackDown()
    {
        PlayerDataManager.Instance.ActivePlayerData.UnlockWeaponSkills_2001[1] = true;
        SaveData();

        HardGuidePanelController.Instance.ShowHardGuide(11041);

        /* 更新UI */
        EquipWeapon.Instance.UpdateCurrentWeaponUnlockAbility();
    }
}
