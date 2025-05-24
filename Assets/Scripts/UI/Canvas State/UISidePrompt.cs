using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UISidePrompt : MonoBehaviour
{
    public static UISidePrompt Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        btn_test.onClick.AddListener(TryShowNewPrompt);
    }

    bool cdOver;
    float showCDCounter;
    float showCD = 0.5f;
    public Button btn_test;
    public List<SidePromptSingle> SidePromptList;
    public List<int> ShowingIndexList;

    private void Update()
    {
        if (!cdOver)
        {
            showCDCounter += Time.deltaTime;
            if (showCDCounter >= showCD) cdOver = true;
        }

    }


    public void TryShowNewPrompt() // test
    {
        if (cdOver) ShowNewPrompt("Test_Name", "999");
        else
        {
            Debug.Log("prompt cd not over");
            StartCoroutine(WaitToShowNewPrompt("Test_Name", "999"));
        }
    }


    public void TryShowNewPrompt(string name = "Test_Name", string count = "999")
    {
        if (cdOver) ShowNewPrompt(name, count);
        else
        {
            StartCoroutine(WaitToShowNewPrompt(name, count));
        }
    }

    IEnumerator WaitToShowNewPrompt(string name, string count)
    {
        while (true)
        {
            yield return null;
            if (cdOver)
            {
                ShowNewPrompt(name, count);
                break;
            }

        }
    }

    void ShowNewPrompt(string name, string count)
    {
        Debug.Log("ShowNewPrompt 1");
        showCDCounter = 0;
        cdOver = false;

        int lastIndex = ShowingIndexList.Count > 0 ? ShowingIndexList[ShowingIndexList.Count - 1] : -1;
        int newIndex = lastIndex == SidePromptList.Count - 1 ? 0 : lastIndex + 1;
        Debug.Log(lastIndex + " : " + newIndex);

        /* 移动其他prompts */
        foreach (var i in ShowingIndexList)
        {
            Debug.Log($"{i}");
            SidePromptList[i].MoveUp();
        }

        /* 添加并显示新prompt */
        if (ShowingIndexList.Count == SidePromptList.Count) RemoveOldestFromShowingList();
        ShowingIndexList.Add(newIndex);
        SidePromptList[newIndex].Show(name, count);

    }

    public void RemoveOldestFromShowingList()
    {
        ShowingIndexList.Remove(ShowingIndexList[0]);
    }
}
