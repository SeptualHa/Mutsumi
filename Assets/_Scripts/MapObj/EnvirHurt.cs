using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvirHurt : Hurt
{
    [SerializeField] protected bool canGetPlayerHit;
    [SerializeField] protected bool canGetEnemyHit;
    [SerializeField] protected bool canGetEnvirHit;

    public EnvirHurt()
    {
        hurtType = 1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<Hit>()) return;
        bool flag = false;
        if (canGetPlayerHit && other.GetComponent<PlayerHit>()) flag = true;
        else if (canGetEnemyHit && other.GetComponent<EnemyHit>()) flag = true;
        else if (canGetEnvirHit && other.GetComponent<EnvirHurt>()) flag = true;

        if (flag) currentHits.Add(other.GetComponent<Hit>());
    }
}
