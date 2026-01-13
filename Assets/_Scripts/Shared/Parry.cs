using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parry : MonoBehaviour
{
    public GameObject successEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("parry");
        Hit hit = other.GetComponent<Hit>();
        if (!hit || !hit.canBeParied) return;

        Debug.Log("parry get hit");
        other.GetComponent<Hit>().SetIsParriedTrue();
        UIDustController.Instance.UpdateDust(1f);

        PlayerController.Instance.ResetAltCharAttack();
        PlayerController.Instance.SetParrySuccessInvulnerable();
        GameManager.Instance.SetParryTimeScale();

        successEffect.SetActive(true);
    }
}
