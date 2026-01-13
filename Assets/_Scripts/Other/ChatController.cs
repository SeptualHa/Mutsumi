using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;


public enum e_ChatFunc
{
    open, close, reset, wait, anim, emote, npc_chat, npc_state, play_anime, scene_event, get_item, branch
}

public enum e_BranchCondition
{
    none, has_item
}


public class ChatController : MonoBehaviour
{
    public static ChatController Instance;


    private Dictionary<e_ChatFunc, UnityAction<string>> functions = new Dictionary<e_ChatFunc, UnityAction<string>>();

    delegate bool CheckCondition(string prm);
    private Dictionary<e_BranchCondition, CheckCondition> conditions = new Dictionary<e_BranchCondition, CheckCondition>();

    public bool isPlaying;
    [SerializeField] private cfg.mtm.Chat currentChat;
    [SerializeField] private string content;
    [SerializeField] private string currentText;
    [SerializeField] private int currentWordIndex;
    [SerializeField] private bool isContentOver;
    [SerializeField] private bool isWaiting;
    [SerializeField] private bool isWaitingAnime;
    [SerializeField] private float showInterval = 0.02f;
    [SerializeField] private float timer;

    [SerializeField] private bool doAddAllChars;



    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        functions.Add(e_ChatFunc.open, OpenChatPanel);
        functions.Add(e_ChatFunc.close, CloseChatPanel);
        functions.Add(e_ChatFunc.reset, ResetChatPanel);
        functions.Add(e_ChatFunc.wait, ChatWait);
        functions.Add(e_ChatFunc.anim, PlayAnimation);
        functions.Add(e_ChatFunc.emote, PlayEmote);
        functions.Add(e_ChatFunc.npc_chat, SetNPCChat);
        functions.Add(e_ChatFunc.npc_state, SetNPCState);
        functions.Add(e_ChatFunc.play_anime, PlayAnime);
        functions.Add(e_ChatFunc.scene_event, RaiseSceneEvent);
        functions.Add(e_ChatFunc.get_item, GetItem);
        functions.Add(e_ChatFunc.branch, ShowBranch);

        conditions.Add(e_BranchCondition.none, new CheckCondition(NoneCondition));
        conditions.Add(e_BranchCondition.has_item, new CheckCondition(HasItem));
    }

    private void Update()
    {
        if (isPlaying && !isContentOver && !isWaiting && !isWaitingAnime)
        {
            AnalysisContent();
        }
    }


    public void StartChat(int id)
    {
        SetCurrentChat(id);
        isPlaying = true;
        isWaiting = false;
        isWaitingAnime = false;

        if (!InputController.Instance) return;
        /* 禁用角色输入 */
        InputController.Instance.SwitchUIInput();
    }

    void EndChat()
    {
        CloseChatPanel();
        isPlaying = false;

        if (!InputController.Instance) return;
        /* 启用角色输入 */
        InputController.Instance.SwitchCharInput();
        //PlayerController.Instance.PlayChatAnimation("blank");
    }

    void SetCurrentChat(int id)
    {
        currentChat = TableManager.tables.TbChat.Get(id);
        content = currentChat.Content.Replace("\\n", "\n"); ;
        currentWordIndex = 0;
        isContentOver = false;
        isWaiting = false;
    }

    void AnalysisContent()
    {
        if (GetCurrentChar().Equals('^'))
        {
            /* 特殊 */
            doAddAllChars = false;
            AnalysisFunc();
        }
        else
        {
            if (doAddAllChars)
            {
                AddAllCharsToPanel();
                return;
            }

            timer += Time.deltaTime;
            if (timer >= showInterval)
            {
                timer = 0;
                AddCharToPanel();
            }
        }
    }

    void AddCharToPanel()
    {
        ChatPanelController.Instance.AddChar(GetCurrentChar());
        GoToNextChar();
    }
    void AddAllCharsToPanel()
    {
        while (true)
        {
            ChatPanelController.Instance.AddChar(GetCurrentChar());
            GoToNextChar();

            if (isContentOver || GetCurrentChar() == '^') return;
        }
    }

    void AnalysisFunc()
    {
        string name = "";
        string param = "";

        while (true)
        {
            GoToNextChar();

            if (GetCurrentChar() == ':')
            {
                while (true)
                {
                    GoToNextChar();
                    if (GetCurrentChar() == '^') break;
                    else param += GetCurrentChar();
                }
                break;
            }
            else if (GetCurrentChar() == '^') break;
            else name += GetCurrentChar();
        }

        e_ChatFunc e_func = (e_ChatFunc)Enum.Parse(typeof(e_ChatFunc), name);
        functions[e_func].Invoke(param);

        GoToNextChar();
    }

    char GetCurrentChar()
    {
        return content[currentWordIndex];
    }
    void GoToNextChar()
    {
        currentWordIndex++;

        /* 已经读取过小节所有字符 */
        if (currentWordIndex >= content.Length)
        {
            isContentOver = true;
        }
    }
    void GoToNextChat()
    {
        SetCurrentChat(currentChat.NextIndex);
    }
    public void GoToChat(int id)
    {
        SetCurrentChat(id);
    }
    public void DoNext()
    {
        if (isContentOver)
        {
            /* 结束 */
            if (currentChat.NextIndex == 0)
            {
                EndChat();
            }
            /* 结束，进入刷新后就没有的重复对话 */
            else if (currentChat.NextIndex < 0)
            {
                EndChat();
                PlayerController.Instance.CurrentInteracting.GetComponent<TalkWith>().chat = currentChat.NextIndex;
            }
            /* 开始下一个chat */
            else
            {
                GoToNextChat();
            }
        }
        else
        {
            doAddAllChars = true;
        }
    }




    public string GetTalkerName()
    {
        return currentChat != null ? currentChat.TalkerName : "default";
    }
    public string GetTalkerImage()
    {
        return currentChat != null ? currentChat.TalkerImage : "default";
    }



    #region functions

    void OpenChatPanel(string str = "")
    {
        ChatPanelController.Instance.UIShow();
    }
    void CloseChatPanel(string str = "")
    {
        ChatPanelController.Instance.UIExit();
    }
    void ResetChatPanel(string str = "")
    {
        ChatPanelController.Instance.ResetPanel();
    }
    void ChatWait(string str)
    {
        isWaiting = true;
        StartCoroutine(IEChatWait(float.Parse(str)));
    }
    IEnumerator IEChatWait(float time)
    {
        yield return new WaitForSeconds(time);
        isWaiting = false;
    }
    void PlayAnimation(string str)
    {
        string[] strs = str.Split(',');
        int character = int.Parse(strs[0]);
        Debug.Log($"Character_{character} plays animation_{strs[1]}");
        NPCManager.Instance.PlayAnimation(character, strs[1]);
    }
    void PlayEmote(string str)
    {
        string[] strs = str.Split(',');
        int character = int.Parse(strs[0]);
        Debug.Log($"Character_{character} plays emote_{strs[1]}");
    }
    void SetNPCChat(string str)
    {
        string[] strs = str.Split(',');
        e_NPC npc = (e_NPC)Enum.Parse(typeof(e_NPC), strs[0]);
        int id = int.Parse(strs[1]);
        NPCManager.Instance.SetNPCChat(npc, id);
    }
    void SetNPCState(string str)
    {
        string[] strs = str.Split(',');
        e_NPC npc = (e_NPC)Enum.Parse(typeof(e_NPC), strs[0]);
        int id = int.Parse(strs[1]);
        NPCManager.Instance.SetNPCState(npc, id);
    }
    void PlayAnime(string str)
    {
        isWaitingAnime = true;
        AnimePanelController.Instance.PlayAnime(str);
    }
    void RaiseSceneEvent(string str)
    {
        ThisScene.Instance.RaiseEvent(int.Parse(str));
    }
    void GetItem(string str)
    {
        string[] strs = str.Split(',');

        string test = "";
        for (int i = 0; i < strs.Length; i++)
        {
            test += strs[i];
            test += ";";
        }
        Debug.Log(test);

        BagManager.Instance.UpdatePlayerItems(int.Parse(strs[0]), int.Parse(strs[1]), 1);
    }
    void ShowBranch(string str)
    {
        string[] branches = str.Split("|");
        string[] branchPrms;

        int i = 0;
        foreach (string branch in branches)
        {
            branchPrms = branch.Split(";");

            if (CheckBranchCondition(branchPrms[0]))
            {
                BranchPanelController.Instance.SetBranch(i, branchPrms[2], int.Parse(branchPrms[1]));
                i++;
            }
        }

        if (i > 0)
        {
            ChatPanelController.Instance.OpenBranchPanel();
        }
    }

    #endregion

    public void EndAnime()
    {
        isWaitingAnime = false;
    }




    /* 选项是否满足显示条件 */
    bool CheckBranchCondition(string prm)
    {
        string[] prms = prm.Split(":");
        e_BranchCondition condition = (e_BranchCondition)Enum.Parse(typeof(e_BranchCondition), prms[0]);
        return conditions[condition].Invoke(prms.Length > 1 ? prms[1] : "");
    }


    #region conditions
    bool NoneCondition(string prm)
    {
        return true;
    }
    bool HasItem(string prm)
    {
        string[] prms = prm.Split(",");
        int item_id = int.Parse(prms[0]);
        int count = int.Parse(prms[1]);

        int has_count = BagManager.Instance.GetItemCount(item_id);

        if (count == 0)
        {
            return has_count == 0;
        }
        else
        {
            return has_count >= count;
        }
    }
    #endregion
}
