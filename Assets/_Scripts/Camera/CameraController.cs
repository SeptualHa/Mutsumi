using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance;

    CinemachineConfiner2D confiner;

    CinemachineVirtualCamera virtualCamera;

    public NoiseSettings noiseSettings;

    private Coroutine coroutine_reset_damping;
    private Coroutine coroutine_reset_death_zone;

    private void Awake()
    {
        Instance = this;


        confiner = GetComponent<CinemachineConfiner2D>();
        virtualCamera = GetComponent<CinemachineVirtualCamera>();
    }


    void Start()
    { }

    private void OnDestroy()
    {
        Instance = null;
    }

    public void GetNewBorder()
    {
        Debug.Log("CameraController > GetNewBorder() >>> 0");
        var obj = GameObject.FindGameObjectWithTag("CameraBorder");


        if (obj != null)
        {
            Debug.Log("CameraController > GetNewBorder() >>> 1  " + obj.name);
            confiner.m_BoundingShape2D = obj.GetComponent<Collider2D>();
        }
        else
        {
            Debug.Log("CameraController > GetNewBorder() >>> 1 obj == null");
            confiner.m_BoundingShape2D = null;
        }

        confiner.InvalidateCache();
    }

    public void SwitchBorder(Collider2D col, float damping = 3)
    {
        if (coroutine_reset_damping != null) StopCoroutine(coroutine_reset_damping);

        confiner.m_Damping = damping;
        confiner.m_BoundingShape2D = col;
        confiner.InvalidateCache();

        coroutine_reset_damping = StartCoroutine(IEResetDamping());

        IEnumerator IEResetDamping()
        {
            yield return new WaitForSeconds(1);
            confiner.m_Damping = 3;
        }
    }

    public Collider2D GetBorder()
    {
        return confiner.m_BoundingShape2D;
    }

    public void SetCameraPos(Vector3 pos)
    {
        transform.parent.position = pos;
    }

    public void SetDeadZoneWidth()
    {
        if (coroutine_reset_death_zone != null) StopCoroutine(coroutine_reset_death_zone);

        virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>().m_DeadZoneWidth = 0;
        coroutine_reset_death_zone = StartCoroutine(IEResetDeathZone());

        IEnumerator IEResetDeathZone()
        {
            yield return new WaitForSeconds(0.5f);
            virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>().m_DeadZoneWidth = 0.25f;
        }
    }


    /*
    public void StartShake(float strength, float shakeDuration, float pauseDuration)
    {
        Debug.Log("Start shaking.");
        //StartCoroutine(Pause(pauseDuration));
        StartCoroutine(Shake(strength, shakeDuration));
    }

    IEnumerator Shake(float strength, float duration)
    {
        CinemachineBasicMultiChannelPerlin noise = virtualCamera.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();

        noise.m_NoiseProfile = noiseSettings;
        noise.m_FrequencyGain = strength;

        yield return new WaitForSecondsRealtime(duration);

        virtualCamera.DestroyCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
    }

    IEnumerator Pause(float duration)
    {
        Time.timeScale = 0.1f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1.0f;
    }
    */
}
