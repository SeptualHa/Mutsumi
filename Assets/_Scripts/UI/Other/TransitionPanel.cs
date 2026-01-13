using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TransitionPanel : MonoBehaviour
{
    public static TransitionPanel Instance;
    [SerializeField] private int currentType = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(transform.parent.gameObject);
        }

        animator = GetComponent<Animator>();
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private Animator animator;

    public bool FullyDisplayed()
    {
        return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1;
    }

    public void ShowTransition(int type)
    {
        currentType = type;
        animator.Play("show_" + currentType);
    }
    public void ExitTransition()
    {
        animator.Play("exit_" + currentType);
    }
    public void ExitTransition(float time)
    {
        StartCoroutine(ExitTransitionLater(time));
    }
    IEnumerator ExitTransitionLater(float time)
    {
        yield return new WaitForSeconds(time);
        ExitTransition();
    }
}
