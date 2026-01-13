using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum e_NPC
{
    none, umiri, uika, nyamu, sakiko, tomori, anon, raana, soyo, taki, mtm, mts
}

/* ------------------------------------------ */

[Serializable]
public class NPCState
{
    public e_NPC npc;
    public int state;
    public int chat;

    public NPCState(int p_npc)
    {
        npc = (e_NPC)p_npc;
        state = p_npc * 1000 + 1;
        chat = int.Parse(string.Concat(p_npc, "0101"));
    }
}

/* ------------------------------------------ */

public class NPCManager : MonoBehaviour
{
    public static NPCManager Instance;

    public Dictionary<e_NPC, NPCController> currentNPCs = new Dictionary<e_NPC, NPCController>();
    public NPCState[] states;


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
        states = PlayerDataManager.Instance.ActivePlayerData.NPCStates;
    }
    void SaveData()
    {
        GameManager.Instance.TrySaveData();
    }


    public void CheckSceneNPCs()
    {
        currentNPCs.Clear();

        cfg.mtm.NPCState mtmNPCState;
        foreach (var state in states)
        {
            mtmNPCState = TableManager.tables.TbNPCState.Get(state.state);
            if (mtmNPCState.SceneIndex == GameManager.Instance.SceneIndex)
            {
                /* 激活npc */
                Debug.Log("CheckSceneNPCs > Instanciate Prefeb/NPC/" + state.npc);
                var prefab = Resources.Load<NPCController>("Prefeb/NPC/" + state.npc);
                if (prefab == null)
                {
                    Debug.LogWarning("CheckSceneNPCs > can not find prefab path : " + state.npc);
                    return;
                }
                var obj = Instantiate(prefab);
                obj.InitiateNPC(mtmNPCState);

                currentNPCs.Add(state.npc, obj);
            }
        }
    }

    public int GetChat(e_NPC npc)
    {
        foreach (var state in states)
        {
            if (npc == state.npc)
            {
                Debug.Log("GetChat() > " + state.chat);
                return state.chat;
            }
        }
        Debug.LogWarning("GetChatId > can not find npc");
        return 0;
    }

    public void SetNPCChat(e_NPC npc, int id)
    {
        foreach (var state in states)
        {
            if (npc == state.npc)
            {
                state.chat = id;
                SaveData();
                if (currentNPCs.ContainsKey(npc))
                {
                    currentNPCs[npc].SetTalkWithChat();
                }
                return;
            }
        }
        Debug.LogWarning("SetNPCChat > can not find npc");
    }

    public void SetNPCState(e_NPC npc, int id)
    {
        foreach (var state in states)
        {
            if (npc == state.npc)
            {
                state.state = id;
                SaveData();
                return;
            }
        }
        Debug.LogWarning("SetNPCState > can not find npc");
    }

    public void PlayAnimation(int index, string name)
    {
        if (index == 0)
        {
            PlayerController.Instance.PlayChatAnimation(name);
        }
        else
        {
            if (currentNPCs.ContainsKey((e_NPC)index))
            {
                currentNPCs[(e_NPC)index].GetComponent<Animator>().Play(name);
            }
            else
            {
                Debug.LogWarning("找不到动画对象：" + (e_NPC)index);
            }
        }
    }

}
