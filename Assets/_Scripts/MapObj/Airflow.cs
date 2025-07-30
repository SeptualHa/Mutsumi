using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Airflow : MonoBehaviour
{
    [SerializeField] private AirflowCol airflowColX;
    [SerializeField] private AirflowCol airflowColY;
    [Space]
    [SerializeField] private Vector2 airflowVelocity;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //PlayerController.Instance.SetIsInAirflowTrue();
        ActivateAirflowCols();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerController.Instance.SetIsInAirflowTrue();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController.Instance.SetIsInAirflowFalse();
        InactivateAirflowCols();
    }

    void ActivateAirflowCols()
    {
        if (airflowVelocity.x != 0) airflowColX?.ActivateCol(Vector2.right * airflowVelocity.x);
        if (airflowVelocity.y != 0) airflowColY?.ActivateCol(Vector2.up * airflowVelocity.y);
    }

    void InactivateAirflowCols()
    {
        airflowColX?.InactivateCol();
        airflowColY?.InactivateCol();
    }
}
