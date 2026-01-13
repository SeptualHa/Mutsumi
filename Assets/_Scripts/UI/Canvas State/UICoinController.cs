using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICoinController : MonoBehaviour
{
    public static UICoinController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }


    public Image img_coin;
    public TMP_Text txt_count;

    [SerializeField] private float updateAnimTime;
    [SerializeField] private float updateRefreshTime;

    public void InitiateCoin(string count)
    {
        img_coin.sprite = Resources.Load<Sprite>("Art/Item/" + TableManager.tables.TbItem.Get(10001).Image);
        txt_count.text = count;
    }

    public void UpdateCoinCount(int count)
    {
        StopCoroutine("UpdateCoinAniamtion");
        StartCoroutine("UpdateCoinAniamtion", count);
    }

    IEnumerator UpdateCoinAniamtion(int count)
    {
        float now = int.Parse(txt_count.text);
        float speed = Mathf.Abs(now - count) / updateAnimTime;
        bool increase = count > now;
        while (now != count)
        {
            now += speed * updateRefreshTime;
            if (increase ? now > count : now < count) now = count;
            txt_count.text = now.ToString("F0");
            yield return new WaitForSeconds(updateRefreshTime);
        }
    }
}
