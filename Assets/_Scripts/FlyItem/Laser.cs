using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Laser : MonoBehaviour
{
    [Space]
    public bool fireTrigger;
    public float testTime = 0.3f;

    public LineRenderer lineRenderer;
    public ParticleSystem pS;
    protected HitOverlap hitOverlap;
    [SerializeField] float width_multiply = 0.8f;

    //  持续时间
    [SerializeField] float fireTime;
    [SerializeField] float time;
    float timeCounter;

    //  起始点
    Vector2 start;
    Vector2 end;

    [Space]
    [Header("WIdth变化参数")]
    [SerializeField] int updateIndex;
    [SerializeField] float targetWidth;
    [Space]
    public float[] updateWidths;
    public float[] updateTimes;
    [Space]
    public float updateLerp = 0.1f;
    public float disableLerp = 0.2f;


    public void SetLaser(Vector2 start, Vector2 end, float time)
    {
        this.start = start;
        this.end = end;
        fireTime = time == 0 ? testTime : time;

        fireTrigger = true;
    }

    void SetOverlap(Vector2 start, Vector2 end)
    {
        InitHitOverlap();
        Vector2 center = (start + end) / 2;
        Vector2 size = new Vector2(lineRenderer.widthMultiplier * width_multiply, Vector2.Distance(start, end));
        Vector2 direction = end - start;
        float angle = 180f - Mathf.Atan2(direction.x, direction.y) * 180 / Mathf.PI;
        hitOverlap.SetOverlap(center, size, angle);
    }

    private void Awake()
    {
        InitHitOverlap();
    }

    void InitHitOverlap()
    {
        if (hitOverlap == null) hitOverlap = GetComponent<HitOverlap>();
    }

    void Update()
    {
        if (fireTrigger) Fire();

        UpdateLaser();
        SetOverlap(start, end);
    }

    public void Fire()
    {
        Fire(start, end, fireTime);
    }

    void Fire(Vector2 start, Vector3 end, float time)
    {
        //Debug.Log("Fire");
        fireTrigger = false;

        this.time = time;
        timeCounter = 0;

        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        EnableLaser();
    }

    void EnableLaser()
    {
        lineRenderer.widthMultiplier = 0;
        updateIndex = 0;
        targetWidth = 0;
        lineRenderer.enabled = true;
        if (pS) pS.Play();
    }

    void UpdateLaser()
    {
        if (!lineRenderer.enabled) return;

        if (timeCounter < time) timeCounter += Time.deltaTime;

        if (time > 0 && timeCounter >= time)
        {
            lineRenderer.widthMultiplier = Mathf.Lerp(lineRenderer.widthMultiplier, 0, disableLerp);
            if (lineRenderer.widthMultiplier < 0.001f) DisableLaser();
            return;
        }

        if (updateIndex < updateTimes.Length)
        {
            if (timeCounter >= updateTimes[updateIndex])
            {
                targetWidth = updateWidths[updateIndex];
                updateIndex++;
            }
        }
        lineRenderer.widthMultiplier = Mathf.Lerp(lineRenderer.widthMultiplier, targetWidth, updateLerp);
    }

    void DisableLaser()
    {
        lineRenderer.enabled = false;
        if (pS)
        {
            pS.Stop();
        }

        //LaserPool.Instance.Release(this);
        gameObject.SetActive(false);
    }

}
