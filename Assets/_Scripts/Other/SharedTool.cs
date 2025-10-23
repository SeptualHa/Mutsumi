using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class SharedTool
{
    /*
    private static SharedTool instance;
    public static SharedTool Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new SharedTool();
            }
            return instance;
        }
    }*/

    public static bool CustomTimer(ref float timer, float duration)
    {
        if (timer >= duration) return true;
        timer += Time.deltaTime;
        return false;
    }
    public static void CustomTimer(ref float timer, float duration, ref bool isOver)
    {
        if (isOver) return;

        timer += Time.deltaTime;
        if (timer >= duration)
        {
            isOver = true;
        }
    }

    public static bool IsAnimationEnd(Animator animator)
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
    public static bool IsAnimationEnd(Animator animator, string name)
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name) && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
}
