using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ReadKey : MonoBehaviour
{
    public KeyCode keyCode;
    public bool useAnyKey;
    private bool keyDowned;
    public UnityEvent OnKeyDown;
    void Start()
    {
        GameManager.Instance.SwitchCursor(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (keyDowned)
        {
            return;
        }


        if (useAnyKey && Input.anyKeyDown)
        {
            keyDowned = true;
            OnKeyDown.Invoke();
            return;
        }

        if (Input.GetKeyDown(keyCode))
        {
            keyDowned = true;
            OnKeyDown.Invoke();
            return;
        }
    }
}
