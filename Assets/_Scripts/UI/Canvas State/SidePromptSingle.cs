using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SidePromptSingle : MonoBehaviour
{
    float targetA;
    float targetY;
    bool doneExit = true;
    float showTimeCounter;
    float showTime = 3;
    float t_show = 0.01f;
    float t_move = 0.02f;
    float showY = 20;
    float moveY = 60;

    CanvasGroup canvasGroup;
    RectTransform rectTransform;
    public TMP_Text txt_name;
    public TMP_Text txt_count;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();

        canvasGroup.alpha = 0;
        rectTransform.localPosition = new Vector3(-110, 0, 0);
    }

    private void Update()
    {
        if (canvasGroup.alpha != targetA) canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetA, t_show);

        if (rectTransform.localPosition.y != targetY)
        {
            rectTransform.localPosition = new Vector3(-110,
                Mathf.Lerp(rectTransform.localPosition.y, targetY, t_move),
                0);
        }

        showTimeCounter += Time.deltaTime;
        if (showTimeCounter >= showTime && !doneExit)
        {
            doneExit = true;
            Exit();
        }
    }

    public void Show(string name,string count)
    {
        GetComponent<TMP_Text>().text = name;
        txt_name.text = name;
        txt_count.text = count;

        canvasGroup.alpha = 0;
        rectTransform.localPosition = new Vector3(-110, 0, 0);
        showTimeCounter = 0;
        doneExit = false;

        targetA = 1;
        targetY = showY;
    }
    public void Exit()
    {
        targetA = 0;
        targetY += showY;

        UISidePrompt.Instance.RemoveOldestFromShowingList();
    }
    public void MoveUp()
    {
        targetY += moveY;
    }
}
