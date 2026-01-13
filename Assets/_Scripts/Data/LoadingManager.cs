using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingManager : MonoBehaviour
{
    public GameObject PlayerCoreObj;

    private void Awake()
    {
        LoadPlayer();
    }

    public void LoadPlayer()
    {
        if (PlayerController.Instance == null)
        {
            GameManager.Instance.CoreObj = Instantiate<GameObject>(PlayerCoreObj);
        }
        GameManager.Instance.LoadRestPoint();
    }
}
