using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GuitarPuzzle : MonoBehaviour
{
    [SerializeField] int[] puzzle;

    [Space]
    [SerializeField] private bool active;
    public UnityEvent OnPuzzleClear;

    private void OnDisable()
    {
        InactivatePuzzle();
    }

    private void Update()
    {
        CheckActivate();
    }

    void CheckActivate()
    {
        Vector3 viewportPoint = Camera.main.WorldToViewportPoint(transform.position);
        if(viewportPoint.x <= 0.01f || viewportPoint.x >0.99f || viewportPoint.y <= 0.01f || viewportPoint.y > 0.99f)
        {
            InactivatePuzzle();
        }
        else
        {
            ActivatePuzzle();
        }
    }
    public void TestEvent()
    {
        Debug.Log($"{name} -> Puzzle Clear!");
    }

    void CheckRecord()
    {
        if (GuitarRecord.Instance.IsConsistentSequence(puzzle))
        {
            OnPuzzleClear.Invoke();
        }
    }

    void ActivatePuzzle()
    {
        if (active) return;

        GuitarRecord.Instance.OnAddRecord.AddListener(CheckRecord);
        active = true;
    }

    void InactivatePuzzle()
    {
        if (!active) return;

        GuitarRecord.Instance.OnAddRecord.RemoveListener(CheckRecord);
        active = false;
    }
}
