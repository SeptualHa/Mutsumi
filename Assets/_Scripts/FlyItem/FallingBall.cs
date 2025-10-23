using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingBall : FlyItem
{
    public float time;
    public float ignoreGroundTime;
    public float delayDestroyTime;
    [SerializeField] private float timeCounter;
    private Rigidbody2D rb;
    public Animator animator;
    public Hit hit;
    public ParticleSystem psTrail;
    public ParticleSystem psTouchGround;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (SharedTool.CustomTimer(ref timeCounter, time))
        {
            Destroy(gameObject);
        }
    }

    public override void InitFlyItem(Vector2 startPos)
    {
        transform.position = startPos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (timeCounter < ignoreGroundTime) return;

        if (collision.gameObject.layer == 6)
        {
            animator.SetTrigger("Break");
            psTrail.Stop();
            psTouchGround.Play();
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            hit.gameObject.layer = 0;
            StartCoroutine(DelayDestroy());
        }
    }

    IEnumerator DelayDestroy()
    {
        yield return new WaitForSeconds(delayDestroyTime);
        Destroy(gameObject);
    }
}
