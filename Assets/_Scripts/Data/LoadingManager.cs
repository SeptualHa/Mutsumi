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
        if (PlayerController.Instance == null) Instantiate(PlayerCoreObj);
        GameManager.Instance.SetTargetScene(PlayerDataManager.Instance.ActivePlayerData.CurrentSceneIndex);
        GameManager.Instance.SetTargetPosition(PlayerDataManager.Instance.ActivePlayerData.CurrentPosition);
    }
}
