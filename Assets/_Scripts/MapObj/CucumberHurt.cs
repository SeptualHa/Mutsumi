using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CucumberHurt : EnvirHurt
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<Hit>()) return;

        if (other.transform.parent.GetComponent<Cucumber>()) return;

        Debug.Log(other.name);

        currentHits.Add(other.GetComponent<Hit>());
    }
}
