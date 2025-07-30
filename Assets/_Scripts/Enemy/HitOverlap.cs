using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class HitOverlap : MonoBehaviour
{
    private Hit hit;
    [SerializeField] bool defaultInit;
    [SerializeField] float hitInterval;
    float intervalCounter;
    [SerializeField] Vector2 center;
    [SerializeField] Vector2 size;
    [SerializeField] float angle;
    bool _init;

    private void Awake()
    {
        hit = GetComponent<Hit>();
    }

    private void OnEnable()
    {
        intervalCounter = hitInterval;

        if(defaultInit) _init = true;
    }

    private void OnDisable()
    {
        _init = false;
    }

    private void Update()
    {
        if (!_init) return;

        intervalCounter += Time.deltaTime;

        if(intervalCounter >=hitInterval)
        {
            CheckHit();
            intervalCounter = 0;
        }
    }

    void CheckHit()
    {
        Collider2D[] cols = Physics2D.OverlapBoxAll(center, size, angle,1<<13);

        foreach(var col in cols)
        {
            if (hit.CheckCanHit(col))
            {
                col.GetComponent<Hurt>().AddHit(hit);
            }
        }
    }
    private void OnDrawGizmos()
    {
        float mC = 1f / 2;

        float mWidth = size.x;
        float mHeight = size.y;

        float v_angle = angle * Mathf.PI / 180;
        float mSin = Mathf.Sin(v_angle);
        float mCos = Mathf.Cos(v_angle);

        float x_Lu = (-mC * (mWidth * mCos + mHeight * mSin)) + center.x;
        float y_Lu = (mC * (mHeight * mCos - mWidth * mSin)) + center.y;
        float x_Ru = (mC * (mWidth * mCos - mHeight * mSin)) + center.x;
        float y_Ru = (mC * (mWidth * mSin + mHeight * mCos)) + center.y;
        float x_Rd = (mC * (mWidth * mCos + mHeight * mSin)) + center.x;
        float y_Rd = (mC * (mWidth * mSin - mHeight * mCos)) + center.y;
        float x_Ld = (mC * (mHeight * mSin - mWidth * mCos)) + center.x;
        float y_Ld = (-mC * (mHeight * mCos + mWidth * mSin)) + center.y;

        Vector2 mLU, mRU, mRD, mLD;
        mLU = new Vector2(x_Lu, y_Lu);
        mRU = new Vector2(x_Ru, y_Ru);
        mRD = new Vector2(x_Rd, y_Rd);
        mLD = new Vector2(x_Ld, y_Ld);

        Gizmos.color = Color.yellow;
        //Gizmos.DrawCube(center, size); 
        Gizmos.DrawLine(mLU, mRU);
        Gizmos.DrawLine(mRU, mRD);
        Gizmos.DrawLine(mRD, mLD);
        Gizmos.DrawLine(mLD, mLU);
    }

    public void SetOverlap(Vector2 center,Vector2 size, float angle)
    {
        this.center = center;
        this.size = size;
        this.angle = angle;

        _init = true;
    }

}
