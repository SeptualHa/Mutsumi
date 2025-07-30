using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    public Collider2D grCol;

    private void Update()
    {
        if (grCol.bounds.Contains(transform.position))
        {
            Debug.Log("contains");
        }
        else
        {
            Debug.Log("does not contain");
        }
    }
}
