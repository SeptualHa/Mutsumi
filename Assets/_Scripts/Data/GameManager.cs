using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject CoreObj;
    public int SceneIndex;
    public int TargetSceneIndex;
    public Vector3 TargetPosition;
    public int TargetFaceDirection;
    public int CameraBorderIndex;
    public int CameraFollowIndex;
    [SerializeField] private Vector3 shortPos;

    private bool trySave;
    [SerializeField] private float saveInterval = 5f;
    private bool delaySaving;
    [SerializeField] private float saveDelay = 5f;
    private float saveIntervalTimer;
    /*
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
    */

    [Header("TimeScale")]
    [SerializeField] private float hitTimeScale;
    //[SerializeField] private float hurtTimeScaleDuration;
    //[SerializeField] private float hurtTimeScale;
    [SerializeField] private float parryTimeScaleDuration;
    [SerializeField] private float parryTimeScale;
    [SerializeField] private float dyingDuration, deadDuration, killDuration;
    [SerializeField] private float killTimeScale;
    private Coroutine _normalCoroutine;
    private Coroutine _killCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        //SceneIndex = SceneManager.GetActiveScene().buildIndex;
        HideCursor();
    }

    private void Update()
    {
        if (saveIntervalTimer < saveInterval) saveIntervalTimer += Time.deltaTime;
        else if (trySave)
        {
            if (!delaySaving) StartCoroutine(IEDelaySave());
        }
    }

    public void TrySaveData(bool forced = false)
    {
        if (forced)
        {
            /* 进入新场景、死亡、休息 */
            SaveData();
        }
        else
        {
            /* 尝试存储 */
            if (saveIntervalTimer >= saveInterval)
            {
                if (!delaySaving) StartCoroutine(IEDelaySave());
            }

            trySave = true;
        }
    }
    IEnumerator IEDelaySave()
    {
        delaySaving = true;
        yield return new WaitForSecondsRealtime(saveDelay);
        SaveData();
        delaySaving = false;
    }
    void SaveData()
    {
        StopCoroutine(IEDelaySave());
        delaySaving = false;

        trySave = false;
        saveIntervalTimer = 0;
        PlayerDataManager.Instance.Save();
    }
    public void SaveRestPoint(Vector3 pos)
    {
        PlayerDataManager.Instance.ActivePlayerData.CurrentSceneIndex = SceneIndex;
        PlayerDataManager.Instance.ActivePlayerData.CurrentPosition = pos;
        PlayerDataManager.Instance.ActivePlayerData.CurrentFaceDirection = PlayerController.Instance.GetFaceDirection();
        PlayerDataManager.Instance.ActivePlayerData.CurrentCameraBorderIndex = CameraBorderIndex;
        PlayerDataManager.Instance.ActivePlayerData.CurrentCameraFollowIndex = CameraFollowIndex;
        Debug.Log(">>>>>> SaveRestPoint complete");
    }
    public void SaveShortPos(Vector3 pos)
    {
        shortPos = pos;
        Debug.Log(">>>>>> SaveShortPos complete");
    }

    public void QuitGame()
    {
        SaveData();
        /*
        if (CoreObj != null)
        {
            Destroy(CoreObj);
            CoreObj = null;
        }*/

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

    }
    public void BackToHomePage()
    {
        SaveData();

        //Debug.LogWarning("BackToHomePage 1");
        SetTargetScene(0);
        TransitionPanel.Instance.ShowTransition(0);
        StartCoroutine(DelayBackToHomePage(0.1f));
    }
    void DestroyCoreObj()
    {
        if (CoreObj != null)
        {
            Destroy(CoreObj);
            CoreObj = null;
        }
    }


    public void SwitchCursor(bool active)
    {
        Cursor.visible = active;
    }
    void HideCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void LoadRestPoint()
    {
        SetTargetScene(PlayerDataManager.Instance.ActivePlayerData.CurrentSceneIndex);
        SetTargetPosition(PlayerDataManager.Instance.ActivePlayerData.CurrentPosition);
        SetTargetFaceDirection(PlayerDataManager.Instance.ActivePlayerData.CurrentFaceDirection);
        SetCameraBorderIndex(PlayerDataManager.Instance.ActivePlayerData.CurrentCameraBorderIndex);
        SetCameraFollowIndex(PlayerDataManager.Instance.ActivePlayerData.CurrentCameraFollowIndex);
    }

    public void SetTargetScene(int index)
    {
        TargetSceneIndex = index;

        //if (index > 2) PlayerDataManager.Instance.ActivePlayerData.CurrentSceneIndex = index;
    }
    public void SetTargetPosition(Vector3 position)
    {
        TargetPosition = position;
    }
    public void SetTargetFaceDirection(int direction)
    {
        TargetFaceDirection = direction;
    }
    public void SetCameraBorderIndex(int index = 0)
    {
        CameraBorderIndex = index;

        //PlayerDataManager.Instance.ActivePlayerData.CurrentCameraBorderIndex = index;
    }
    public void SetCameraFollowIndex(int index = -1)
    {
        CameraFollowIndex = index;

        //PlayerDataManager.Instance.ActivePlayerData.CurrentCameraFollowIndex = index;
    }

    public void GoToScene()
    {
        //_asyncOperation = SceneManager.LoadSceneAsync(TargetSceneIndex);

        if(PlayerController.Instance != null)
        {
            PlayerController.Instance.ClearCurrentElevator();
        }

        SceneManager.LoadScene(TargetSceneIndex);
        SceneIndex = TargetSceneIndex;
    }

    public void GoToSceneDelay(float delay = 0.1f)
    {
        StartCoroutine(DelaySwitch(delay));
    }

    IEnumerator DelaySwitch(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        while (!TransitionPanel.Instance.FullyDisplayed())
        {
            yield return null;
        }
        GoToScene();
    }
    IEnumerator DelayBackToHomePage(float delay)
    {
        //Debug.LogWarning("DelayBackToHomePage 1");
        yield return new WaitForSecondsRealtime(delay);
        //Debug.LogWarning("DelayBackToHomePage 2");

        while (!TransitionPanel.Instance.FullyDisplayed())
        {
            //Debug.LogWarning("DelayBackToHomePage wait...");
            yield return null;
        }

        DestroyCoreObj();
        GoToScene();
        //Debug.LogWarning("DelayBackToHomePage 3");
    }

    public void SetHitTimeScale(float duration)
    {
        if (_killCoroutine != null)
        {
            return;
        }

        if (_normalCoroutine != null)
        {
            StopCoroutine(_normalCoroutine);
        }
        //Debug.LogWarning("SetHitTimeScale()");
        _normalCoroutine = StartCoroutine(IEPauseTime(duration, hitTimeScale));
    }

    /*public void SetHurtTimeScale()
    {
        if (_killCoroutine != null)
        {
            return;
        }

        if (_normalCoroutine != null)
        {
            StopCoroutine(_normalCoroutine);
        }
        Debug.LogWarning("SetHurtTimeScale()");
        _normalCoroutine = StartCoroutine(IEPauseTime(hurtTimeScaleDuration, hurtTimeScale));
    }*/
    public void SetParryTimeScale()
    {
        if (_killCoroutine != null)
        {
            return;
        }

        if (_normalCoroutine != null)
        {
            StopCoroutine(_normalCoroutine);
        }

        //Debug.LogWarning("SetParryTimeScale()");
        _normalCoroutine = StartCoroutine(IEPauseTime(parryTimeScaleDuration, parryTimeScale));
    }

    public void SetKillTimeScale(float duration, UnityAction action)
    {
        if (_normalCoroutine != null)
        {
            StopCoroutine(_normalCoroutine);
        }

        if (_killCoroutine != null)
        {
            StopCoroutine(_killCoroutine);
        }

        //Debug.LogWarning("SetKillTimeScale()");
        _killCoroutine = StartCoroutine(IEPauseTime(duration, killTimeScale, action));
    }

    IEnumerator IEPauseTime(float time, float scale, UnityAction action = null)
    {
        //Debug.Log($"PauseTime() >>> {scale} for {time}s");
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(time);
        Time.timeScale = 1.0f;

        if (action != null)
        {
            action.Invoke();
        }
    }

    public void OnDying()
    {
        PlayerController.Instance.EnterDying();

        ScreenController.Instance.PlayDyingEffect();
        SetKillTimeScale(dyingDuration, ScreenController.Instance.EndSilhoutteEffect);
    }
    public void OnDead()
    {
        /* 读取休息点 */
        LoadRestPoint();

        /* 存储数据 */
        //TrySaveData(true);

        ScreenController.Instance.PlayDeadEffect();
        SetKillTimeScale(deadDuration, OnEndDeadEffect);
    }
    public void OnKill()
    {
        ScreenController.Instance.PlayKillEffect();
        SetKillTimeScale(killDuration, ScreenController.Instance.EndSilhoutteEffect);
    }

    void OnEndDeadEffect()
    {
        Debug.Log("EndDeadEffect");
        StartCoroutine(IEDead());
    }

    IEnumerator IEDead()
    {
        /* 恢复全屏效果、显示死亡UI */
        yield return new WaitForSecondsRealtime(1f);
        ScreenController.Instance.EndSilhoutteEffect();
        yield return new WaitForSecondsRealtime(1f);
        UpperPanelController.Instance.ShowDead();
        yield return new WaitForSecondsRealtime(1f);

        /* 开始 transition */
        TransitionPanel.Instance.ShowTransition(0);
        yield return new WaitForSecondsRealtime(0.1f);
        while (!TransitionPanel.Instance.FullyDisplayed())
        {
            yield return null;
        }

        /* 完全黑屏，加载场景、重置玩家状态 */
        GoToScene();
        PlayerController.Instance.ResetOnRest();
    }

}
