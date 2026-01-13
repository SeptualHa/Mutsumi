using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SavedGamePanelController : MonoBehaviour
{
    public static SavedGamePanelController Instance;

    private TogglesController togglesController;

    [Header("存档信息组件")]
    public GameObject[] blankObjs;
    public GameObject[] savedObjs;
    public TMP_Text[] coinTexts;

    [Header("其他组件")]
    public LoadScene loadScene;

    private void Awake()
    {
        Instance = this;
        togglesController = GetComponent<TogglesController>();

        gameObject.SetActive(false);
    }


    private void OnEnable()
    {
        UpdateSavedGames();

        if (!InputController.Instance) return;

        /* 输入事件*/
        AddInputEvents();
    }

    private void OnDisable()
    {
        if (!InputController.Instance) return;

        /* 输入事件*/
        RemoveInputEvents();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit);
        InputController.Instance.AddCancelAction(UICancel);
        InputController.Instance.AddDeleteAction(OpenCheckDeletePanel);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit, false);
        InputController.Instance.AddCancelAction(UICancel, false);
        InputController.Instance.AddDeleteAction(OpenCheckDeletePanel, false);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate, false);
    }

    public void ReturnFromOther()
    {
        UpdateSavedGames();
        AddInputEvents();
        togglesController.ActivateController();
    }


    #region input事件

    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        gameObject.SetActive(false);
        HomePanelController.Instance.ReturnFromOther();
    }
    public void OpenCheckDeletePanel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        int index = togglesController.GetCurrentIndex() - 1;
        if (PlayerDataManager.Instance.PlayerDataExist(index))
        {
            RemoveInputEvents();
            togglesController.InactivateController();
            CheckDeletePanelController.Instance.OpenPanel(togglesController.GetCurrentIndex() - 1);
        }
        else
        {
            Debug.LogWarning("没有存档，无法删除");
        }
    }

    #endregion

    public void UIOpen()
    {
        gameObject.SetActive(true);
    }

    void UpdateSavedGames()
    {
        for (int i = 0; i < blankObjs.Length; i++)
        {
            UpdateSavedGame(i);
        }
    }

    void UpdateSavedGame(int index)
    {
        PlayerData playerData;
        if (PlayerDataManager.Instance.PlayerDataExist(index))
        {
            blankObjs[index].SetActive(false);
            savedObjs[index].SetActive(true);
            playerData = PlayerDataManager.Instance.GetPlayerDatas(index);
            coinTexts[index].text = GetCoinInData().ToString();
        }
        else
        {
            blankObjs[index].SetActive(true);
            savedObjs[index].SetActive(false);
        }

        int GetCoinInData()
        {

            if (playerData == null)
            {
                return -1;
            }
            else
            {
                int count = 0;
                List<PlayerItem> PlayerItems = playerData.PlayerItems;
                for (int i = 0; i < PlayerItems.Count; i++)
                {
                    if (PlayerItems[i].Id.Equals(10001))
                    {
                        count = PlayerItems[i].Count;
                        break;
                    }
                }
                return count;
            }
        }
    }

    public void CheckSavedGame()
    {
        int index = togglesController.GetCurrentIndex() - 1;
        if (PlayerDataManager.Instance.PlayerDataExist(index))
        {
            /* 已有存档 */
            LoadSavedGame(index);
        }
        else
        {
            /* 没有存档 */
            CreateNewGame(index);
        }
    }

    void LoadSavedGame(int index)
    {
        Debug.Log("加载存档" + (index + 1));
        PlayerDataManager.Instance.SetActivePlayerData(index);
        loadScene.gameObject.SetActive(true);
    }

    void CreateNewGame(int index)
    {
        Debug.Log("创建存档" + (index + 1));
        //index = togglesController.GetCurrentIndex();
        string name = "saved_" + (index + 1);
        PlayerDataManager.Instance.CreateNewPlayerData(name, index);
        LoadSavedGame(index);
    }


}
