using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ChangeScaleByOther : MonoBehaviour
{
    public Transform Other;
    //public Vector2 offset;
    public float scale = 1;


    void Update()
    {
        transform.localScale = new Vector3(Other.localScale.x * scale, scale, scale);
        //transform.localPosition = new Vector3(offset.x * (transform.localScale.x > 0 ? 1 : -1), offset.y, 0);
    }
}
