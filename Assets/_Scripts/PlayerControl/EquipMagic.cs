using UnityEngine;

public class EquipMagic : MonoBehaviour
{
    public static EquipMagic Instance;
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

        InitiateData();

        animator = GetComponent<Animator>();
    }
    void InitiateData()
    {
        equippedMagics = PlayerDataManager.Instance.ActivePlayerData.EquipMagics;
    }
    void SaveData()
    {
        GameManager.Instance.TrySaveData();
    }



    private Animator animator;

    public int usingIndex;
    [SerializeField] private PlayerItem[] equippedMagics;
    private cfg.mtm.Item[] equippedMtmItems = new cfg.mtm.Item[4];
    [SerializeField] private bool[] hasEnoughDust = new bool[4];


    private void Start()
    {
        UpdateMtmItems();
        UIMagicController.Instance.UpdateMagics();
        UpdateHasEnoughDust();
    }

    void UpdateMtmItems()
    {
        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] == null || equippedMagics[i].Id == 0)
            {
                equippedMtmItems[i] = null;
                continue;
            }
            Debug.Log($"EquipMagic > UpdateMtmItems {i} : {equippedMagics[i].Id}");
            //if (TableManager.Instance == null) Debug.Log("TableManager.Instance == null");
            equippedMtmItems[i] = TableManager.tables.TbItem.Get(equippedMagics[i].Id);
        }
    }

    public void UpdateHasEnoughDust(int mode = 0) // 0:检测所有  1:检测hp  2:检测dust
    {
        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] == null || equippedMagics[i].Id == 0)
            {
                hasEnoughDust[i] = false;
                continue;
            }

            if (equippedMtmItems[i].UseCost[0] == 999)
            {
                /* 检测 hp */
                if (mode != 2) hasEnoughDust[i] = PlayerLifeController.Instance.HpMoreThan(equippedMtmItems[i].UseCost[1]);
            }
            else
            {
                /* 检测 dust */
                if (mode != 1) hasEnoughDust[i] = UIDustController.Instance.DustMoreThan(equippedMtmItems[i].UseCost[1]);
            }
        }

        /* 更新UI mask */
        UIMagicController.Instance.UpdateMagicsHasEnoughDust(hasEnoughDust);
    }


    public bool CheckUsable(int index,bool air)
    {
        /* 检查有无装备魔法或 cost 是否足够 */
        if (!hasEnoughDust[index]) return false;
        /* 检查魔法是否是 mtm 或 mts 专用 */
        if ((equippedMtmItems[index].UsableChar == 1 && PlayerController.Instance.IsMortis)
            || (equippedMtmItems[index].UsableChar == 2 && !PlayerController.Instance.IsMortis))
            return false;
        /* 检查魔法在空中或地面是否可用 */
        if (air && !equippedMtmItems[index].UsableAir) return false;
        if (!air && !equippedMtmItems[index].UsableGround) return false;
        usingIndex = index;
        return true;
    }

    public bool TryUseMagic(int index)
    {
        return UIMagicDialogController.Instance.TryUseMagic(equippedMtmItems[index]);
        //AnyEffect.Instance.anyEffects[(EAnyEffect)Enum.Parse(typeof(EAnyEffect), currentDRItem.OnUse)].Invoke(currentDRItem.OnUseArg);
        //BagManager.Instance.UpdatePlayerItems(equippedItems[currentItemIndex].Id, -1);
    }

    public void PlayMagicAnimation(bool ground)
    {
        animator.Play(ground ? "magic_1" : "magic_2");
    }
    public void EndMagicAnimation()
    {
        animator.Play("blank");
    }
    public bool IsAnimationEnd()
    {
        return /*animator.GetCurrentAnimatorStateInfo(0).IsName(currentDRItem.AnimClip) && */animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
    public void PlayHurtAnimation()
    {
        animator.Play("hurt");
    }


    /* state UI */
    public void GetMagicsInfo(out string[] names, out bool[] isSpMagic, out int[] costs, out bool[] isHpCost)
    {
        names = new string[4];
        isSpMagic = new bool[4];
        costs = new int[4];
        isHpCost = new bool[4];

        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] == null || equippedMagics[i].Id == 0) continue;

            names[i] = equippedMtmItems[i].Name;
            isSpMagic[i] = equippedMtmItems[i].Id % 1000 > 900;
            costs[i] = equippedMtmItems[i].UseCost[1];
            isHpCost[i] = equippedMtmItems[i].UseCost[0] == 999;
        }
    }

    /* 装备界面 */
    public PlayerItem GetEquipItem(int index)
    {
        if (index >= equippedMagics.Length) return null;
        return equippedMagics[index];
    }
    public int IncludeItem(int id)
    {
        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] != null && equippedMagics[i].Id == id) return i;
        }
        return -1;
    }
    public bool IsItemAtIndex(int id, int index)
    {
        if (equippedMagics[index] == null) return false;
        return equippedMagics[index].Id == id;
    }
    public void EquipItemToIndex(PlayerItem item, int index)
    {
        int i = IncludeItem(item.Id);

        if (i == index)
        {
            /* 取消当前格子装备的道具 */
            equippedMagics[i] = null;
        }
        else if (i >= 0)
        {
            /* 交换两个格子的装备 */
            equippedMagics[i] = equippedMagics[index];
            equippedMagics[index] = item;
        }
        if (i == -1)
        {
            /* 装备此道具 */
            equippedMagics[index] = item;
        }

        UpdateMtmItems();
        UIMagicController.Instance.UpdateMagics();
        UpdateHasEnoughDust();

        SaveData();
    }
}
