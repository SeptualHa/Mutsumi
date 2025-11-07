using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int SceneIndex;
    public int TargetSceneIndex;
    public Vector3 TargetPosition;

    private AsyncOperation _asyncOperation;
    public bool loaded
    {
        get
        {
            if (_asyncOperation != null && _asyncOperation.isDone)
            {
                _asyncOperation = null;
                return true;
            }
            else return false;
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        SceneIndex = SceneManager.GetActiveScene().buildIndex;
    }


    public void SwitchCursor(bool active)
    {
        Cursor.visible = active;
    }

    public void SetTargetScene(int index)
    {
        TargetSceneIndex = index;
    }
    public void SetTargetPosition(Vector3 position)
    {
        TargetPosition = position;
    }

    public void GoToScene()
    {
        _asyncOperation = SceneManager.LoadSceneAsync(TargetSceneIndex);
        SceneIndex = TargetSceneIndex;
    }

    public void GoToSceneDelay(float delay = 0.1f)
    {
        StartCoroutine(DelaySwitch(delay));
    }

    IEnumerator DelaySwitch(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        while(!TransitionPanel.Instance.FullyDisplayed())
        {
            yield return null;
        }
        GoToScene();
    }

}
