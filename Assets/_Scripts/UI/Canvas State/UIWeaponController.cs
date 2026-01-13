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

        animator = GetComponent<Animator>();
    }

    private Animator animator;

    [SerializeField] GameObject[] weaponSkills = new GameObject[3];
    public Image weaponImage;
    public Image[] img_masks;
    public Image[] img_skillBgs;
    public Color dustColor, healthColor, freeColor;
    [Space]
    [Space]
    [Header("当前角色标识")]
    public Image charImage;
    public Color mtmColor, mtsColor;


    public void UpdateShowingWeapon(Weapon weapon)
    {
        string img;
        int[] costs;
        bool[] isHpCost;
        bool[] unlocks;
        weapon.GetWeaponInfo(out img, out costs, out isHpCost, out unlocks);

        /* 武器图标 */
        weaponImage.sprite = Resources.Load<Sprite>("Art/Weapon/" + img);
        animator.SetTrigger("alt");

        /* 当前角色标识 */
        charImage.color = PlayerController.Instance.IsMortis ? mtsColor : mtmColor;

        /* 特殊武器隐藏技能 */
        if (unlocks.Length == 0)
        {
            foreach (var weaponSkill in weaponSkills)
            {
                weaponSkill.SetActive(false);
            }
            return;
        }

        /* 通常武器更新技能 */
        for (int i = 0; i < 3; i++)
        {
            weaponSkills[i].SetActive(unlocks[i]);
            //Debug.Log($"isHpCost[{i}] = {isHpCost[i]}");
            //Debug.Log($"costs[{i}] = {costs[i]}");
            if (unlocks[i]) img_skillBgs[i].color = isHpCost[i] ? healthColor : costs[i] == 0 ? freeColor : dustColor;
            //txt_costs[i].text = isHpCost[i] ? costs[i] + "%" : costs[i].ToString();
        }
    }

    public void UpdateSkillsUsables(bool up, bool down, bool special)
    {
        img_masks[0].gameObject.SetActive(!up);
        img_masks[1].gameObject.SetActive(!down);
        img_masks[2].gameObject.SetActive(!special);
    }
}
