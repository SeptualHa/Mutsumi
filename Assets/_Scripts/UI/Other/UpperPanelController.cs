using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpperPanelController : MonoBehaviour
{
    public static UpperPanelController Instance;

    [SerializeField]private GameObject deadPanel;

    private void Awake()
    {
        Instance = this;
    }

    public void ExitAllPanels()
    {
        deadPanel.SetActive(false);
    }

    public void ShowDead()
    {
        deadPanel.SetActive(true);
    }
}
