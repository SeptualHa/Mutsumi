using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditorInternal.VersionControl.ListControl;

public class FSM : MonoBehaviour
{
    [Header("基础组件")]
    protected Rigidbody2D rb;
    protected Animator animator;
    protected LifeController lifeController;
    [SerializeField] protected FXController fXController;

    [SerializeField] protected Hurt hurt;


    /* 工具方法 */
    protected void CustomTimer(ref float timer, float duration)
    {
        if (timer >= duration) return;
        timer += Time.deltaTime;
    }
    protected void CustomTimer(ref float timer, float duration, ref bool isOver)
    {
        if (isOver) return;

        timer += Time.deltaTime;
        if (timer >= duration)
        {
            isOver = true;
        }
    }

    /* 通用 */
    public void SetVelocityZero(bool setX = true, bool setY = true)
    {
        if (setX && setY) rb.velocity = Vector2.zero;
        else if (setX) rb.velocity = Vector2.up * rb.velocity.y;
        else if (setY) rb.velocity = Vector2.right * rb.velocity.x;
    }
    /* public void SetGravity()
     {
         if (physicsCheck.IsOnSlope)
         {
             rb.gravityScale = 0;
         }
         else
         {
             rb.gravityScale = normalG;
         }
     }*/

    public void SetInvulnerable(float time = 0)
    {
        hurt.SetInvulnerable(time);
    }
    public void SetInvulnerableFalse()
    {
        hurt.SetInvulnerableFalse();
    }

    /* 动画 */
    public void PlayAnimation(string name)
    {
        animator.Play(name);
    }
    public void PlayAnimation(string name, int layer, float normalizedTime)
    {
        animator.Play(name, layer, normalizedTime);
    }
    public bool IsPlayingAnimation(string name)
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name);
    }

    public bool IsAnimationEnd()
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
    public bool IsAnimationEnd(string name)
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name) && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }


}
