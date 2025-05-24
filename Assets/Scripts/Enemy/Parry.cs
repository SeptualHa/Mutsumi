using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parry : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("parry");
        if (!other.GetComponent<Hit>()) return;
        Debug.Log("parry get hit");

        other.GetComponent<Hit>().SetIsParriedTrue();
    }
}
