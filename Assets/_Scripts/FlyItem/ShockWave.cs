using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockWave : FlyItem
{
    public int direction;
    public float speed;
    public float time;
    private float timeCounter;

    private Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        timeCounter = 0;
    }

    private void Update()
    {
        if(SharedTool.CustomTimer(ref timeCounter, time))
        {
            Destroy(gameObject);
        }
    }

    public override void InitFlyItem(Transform requester)
    {

        direction = requester.localScale.x > 0 ? 1 : -1;

        rb.velocity = new Vector2(speed * direction, 0);
        transform.localScale = new Vector3(direction, 1, 1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            Debug.Log("Shock Wave > Touch Ground");
        }
    }
}
