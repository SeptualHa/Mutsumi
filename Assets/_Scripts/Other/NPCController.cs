using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    public e_NPC npc;
    private Animator animator;
    private TalkWith talkWith;


    public void InitiateNPC(cfg.mtm.NPCState mtmNPCState)
    {
        transform.position = new Vector3(mtmNPCState.ScenePosition[0], mtmNPCState.ScenePosition[1], mtmNPCState.ScenePosition[2]);
        transform.localScale = new Vector3(mtmNPCState.FaceRight ? -1 : 1, 1, 1);

        animator = GetComponent<Animator>();
        animator.Play(mtmNPCState.Animation);

        talkWith = GetComponentInChildren<TalkWith>();
        SetTalkWithChat();
    }

    public void SetTalkWithChat()
    {
        talkWith.chat = NPCManager.Instance.GetChat(npc);
    }

}
