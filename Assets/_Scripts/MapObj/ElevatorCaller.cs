using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ElevatorCaller : MonoBehaviour
{
    public ElevatorController elevatorCtrl;
    public int index;
    [Space]
    public UnityEvent OnInactivate;
    public UnityEvent OnActivate;

    public void CallElevator()
    {
        elevatorCtrl.LaunchTo(index);
    }

    public void InactivateCaller()
    {
        OnInactivate.Invoke();
    }

    public void ActivateCaller()
    {
        OnActivate.Invoke();
    }
}
