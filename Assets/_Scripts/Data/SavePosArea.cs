using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavePosArea : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameManager.Instance.SaveShortPos(transform.position);
    }
}
