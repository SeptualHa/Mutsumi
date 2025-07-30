using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIWeaponController : MonoBehaviour
{
    public static UIWeaponController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    [SerializeField] GameObject[] weaponSkills = new GameObject[3];
    public Image weaponImage;
    public Image[] img_masks;
    public Image[] img_costBgs;
    public TMP_Text[] txt_costs;
    public Color cost1, cost2;



    public void UpdateShowingWeapon(Weapon weapon)
    {
        string img;
        int[] costs;
        bool[] isHpCost;
        bool[] unlocks;
        weapon.GetWeaponInfo(out img, out costs, out isHpCost,out unlocks);

        /* 武器图标 */
        //weaponImage.sprite = Resources.Load<Sprite>("Art/Weapon/" + img);

        /* 特殊武器隐藏技能 */
        if (unlocks.Length == 0)
        {
            foreach(var weaponSkill in weaponSkills)
            {
                weaponSkill.SetActive(false);
            }
            return;
        }

        /* 通常武器更新技能 */
        for (int i = 0;i < 3;i++)
        {
            weaponSkills[i].SetActive(unlocks[i]);
            img_costBgs[i].color = isHpCost[i] ? cost2 : cost1;
            txt_costs[i].text = isHpCost[i] ? costs[i] + "%" : costs[i].ToString();
        }
    }

    public void UpdateSkillsUsables(bool up, bool down, bool special)
    {
        img_masks[0].gameObject.SetActive(!up);
        img_masks[1].gameObject.SetActive(!down);
        img_masks[2].gameObject.SetActive(!special);
    }
}
