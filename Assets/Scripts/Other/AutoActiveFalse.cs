using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoActiveFalse : MonoBehaviour
{
    [SerializeField] private float time;
    private float counter;


    private void FixedUpdate()
    {
        counter += Time.fixedDeltaTime;
        if(counter >= time)
        {
            counter = 0;
            gameObject.SetActive(false);
        }
    }
}
