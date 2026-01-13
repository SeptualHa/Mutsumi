
using System.Collections;
using TMPro;
using UnityEngine;

public class UIMagicDialogController : MonoBehaviour
{
    public static UIMagicDialogController Instance;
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

        animator = GetComponent<Animator>();

        waitForSeconds = new WaitForSeconds(showInterval);
        gameObject.SetActive(false);
    }

    [SerializeField] bool isUsingMagic;
    cfg.mtm.Item curMtmItem;
    [SerializeField] float showInterval;
    WaitForSeconds waitForSeconds;
    [SerializeField] int showIndex;
    string showText;
    [Space]
    private Animator animator;
    public TMP_Text txt_fitter, txt_show;
    //public Image img_panel, img_arrow;
    //public Color color1, color2;

    public bool TryUseMagic(cfg.mtm.Item mtmItem)
    {
        if (isUsingMagic)
        {
            Debug.Log("繁忙中，正在使用魔法");
            return false;
        }

        curMtmItem = mtmItem;
        isUsingMagic = true;
        Chant();

        /* test > 消耗 */
        if (mtmItem.UseCost[0] == 999)
        {
            /* 减少血量 */
            Debug.Log("UIMagicDialogController > TryUseMagic() > 消耗生命值");
            PlayerLifeController.Instance.UpdateAnyHpByCost(mtmItem.UseCost[1] * -1);
        }
        else
        {
            /* 减少Dust */
            Debug.Log("UIMagicDialogController > TryUseMagic() > 消耗 Dust");
            UIDustController.Instance.UpdateDust(mtmItem.UseCost[1] * -1);
        }

        return true;
    }
    public void StopChanting()
    {
        isUsingMagic = false;
        gameObject.SetActive(false);
        StopCoroutine("ShowMagicText");
    }
    public bool IsEnd()
    {
        return !isUsingMagic;
    }

    void Chant()
    {
        Debug.Log(">>> TryUseMagic: " + curMtmItem.Name);

        WaitForSeconds waitForSeconds = new WaitForSeconds(showInterval); // delete

        SetFitterText();
        gameObject.SetActive(true);
        //img_panel.color = PlayerController.Instance.IsMortis ? color2 : color1; 替换为动画
        animator.Play(PlayerController.Instance.IsMortis ? "red_magicDialog" : "green_magicDialog", 1);

        showText = GetShowText();
        txt_show.text = "";
        StartCoroutine("ShowMagicText");
    }

    IEnumerator ShowMagicText()
    {
        for (showIndex = 0; showIndex < showText.Length; showIndex++)
        {
            if (showText[showIndex] == '#')
            {
                // do nothing
            }
            else if (showText[showIndex] == '<')
            {
                int i = showText.IndexOf('>', showIndex); // <。。。>的结束位置
                for (; showIndex <= i; showIndex++)
                {
                    txt_show.text += showText[showIndex];
                }
                showIndex--;
            }
            else
            {
                txt_show.text += showText[showIndex];
            }

            yield return waitForSeconds;
        }

        /* 显示完毕 */
        yield return new WaitForSeconds(.5f); // 临时
        StopChanting();
    }

    void SetFitterText()
    {
        string str = curMtmItem.MagicFitter.Replace("\\n", "\n").Replace("\\t", "\t").Replace("#", "");
        txt_fitter.text = str;
    }
    string GetShowText()
    {
        return curMtmItem.MagicShow.Replace("\\n", "\n").Replace("\\t", "\t");
    }
}
