using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowCanvasGroup : MonoBehaviour
{
    private CanvasGroup cg;
    Coroutine coroutine;

    void GetCg()
    {
        if (cg == null) cg = GetComponent<CanvasGroup>();
    }
    public void Hide()
    {
        GetCg();
        cg.alpha = 0;
    }
    public void Show(float speed = 0.5f)
    {
        GetCg();
        if (coroutine != null) StopCoroutine(coroutine);
        StartCoroutine(IEShow(speed));
    }
    public void Exit(float speed = 0.5f)
    {
        GetCg();
        if (coroutine != null) StopCoroutine(coroutine);
        StartCoroutine(IEExit(speed));
    }

    IEnumerator IEShow(float speed)
    {
        while (cg.alpha != 1)
        {
            cg.alpha += speed * Time.deltaTime;
            if (cg.alpha > 1) cg.alpha = 1;
            yield return null;
        }
    }
    IEnumerator IEExit(float speed)
    {
        while (cg.alpha != 0)
        {
            cg.alpha -= speed * Time.deltaTime;
            if (cg.alpha < 0) cg.alpha = 0;
            yield return null;
        }
    }
}
