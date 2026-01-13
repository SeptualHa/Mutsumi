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
    [Space]
    public bool useBox;
    public Transform hitbox;

    private void Awake()
    {
        if (!useBox) hit = GetComponent<Hit>();
    }

    private void OnEnable()
    {
        intervalCounter = hitInterval;

        if (defaultInit) _init = true;
    }

    private void OnDisable()
    {
        _init = false;
    }

    private void Update()
    {
        if (!_init) return;

        intervalCounter += Time.deltaTime;

        if (intervalCounter >= hitInterval)
        {
            CheckHit();
            intervalCounter = 0;
        }
    }

    void CheckHit()
    {
        if (!useBox)
        {
            CheckOverlapHit();
        }
        else
        {
            CheckBoxHit();
        }
    }
    void CheckOverlapHit()
    {
        Collider2D[] cols = Physics2D.OverlapBoxAll(center, size, angle, 1 << 13);

        foreach (var col in cols)
        {
            if (hit.CheckCanHit(col))
            {
                col.GetComponent<Hurt>().AddHit(hit);
            }
        }
    }
    void CheckBoxHit()
    {
        hitbox.gameObject.SetActive(false);
        hitbox.gameObject.SetActive(true);
    }

    /* private void OnDrawGizmos()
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
     }*/

    public void SetOverlap(Vector2 center, Vector2 size, float angle)
    {
        if (!useBox)
        {
            this.center = center;
            this.size = size;
            this.angle = angle;
        }
        else
        {
            hitbox.position = center;
            hitbox.localScale = size;
            hitbox.eulerAngles = new Vector3(0, 0, angle);
        }
        _init = true;
    }

}
