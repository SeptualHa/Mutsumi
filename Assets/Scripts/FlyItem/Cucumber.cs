using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cucumber : MonoBehaviour
{
    [SerializeField] private float liveTime;
    private float liveCounter;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public BoxCollider2D hitBox;
    public BoxCollider2D hurtBox;
    public ParticleSystem ps;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = rb.GetComponent<SpriteRenderer>();
    }


    private void FixedUpdate()
    {
        /* 降低 v.x */

        /* 自动消失计时 */
        liveCounter += Time.fixedDeltaTime;

        if (liveCounter >= 998)
        {
            if (liveCounter >= 999) ReleaseFromPool();
        }
        else if (liveCounter >= liveTime)
        {
            Break();
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {        
        if(transform.position.y > collision.transform.position.y) hitBox.gameObject.SetActive(false);
    }

    public void ResetState()
    {
        liveCounter = 0;

        hitBox.gameObject.SetActive(true);
        hurtBox.gameObject.SetActive(true);
        spriteRenderer.enabled = true;
    }
    public void SetRandomRotAndColor(Color color,Quaternion quaternion)
    {
        spriteRenderer.color = color;
        transform.rotation = quaternion;
    }

    void ReleaseFromPool()
    {
        CucumberPool.Instance.Release(this);
    }

    public void Break()
    {
        liveCounter = 998;

        hitBox.gameObject.SetActive(false);
        hurtBox.gameObject.SetActive(false);
        spriteRenderer.enabled = false;
        ps.Play();
    }
}
