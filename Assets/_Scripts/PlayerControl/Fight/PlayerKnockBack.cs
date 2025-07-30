using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerKnockBack : MonoBehaviour
{
    public static PlayerKnockBack Instance;

    private Rigidbody2D rb;

    private void Awake()
    {
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
    }

    public void AddForce(Vector2 force)
    {
        Debug.Log("PlayerKnockBack > add force");
        rb.AddForce(force);
    }
}
