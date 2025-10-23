using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int SceneIndex;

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


    public void GoToScene(int index)
    {
        _asyncOperation = SceneManager.LoadSceneAsync(index);
        SceneIndex = index;
    }

    public void GoToSceneDelay(int index, float delay)
    {
        StartCoroutine(DelaySwitch(index, delay));
    }

    IEnumerator DelaySwitch(int index, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        GoToScene(index);
    }
}
