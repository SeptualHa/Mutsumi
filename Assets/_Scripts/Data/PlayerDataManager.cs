using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class PlayerDataInfo
{
    public List<string> fileNameList = new List<string>();
    public List<bool> fileUsableList = new List<bool>();
}


public class PlayerDataManager
{
    private static PlayerDataManager instance;
    public static PlayerDataManager Instance
    {
        get
        {
            if(instance == null)
            {
                instance = new PlayerDataManager();
                instance.GetPlayerDataInfo();
                instance.CreateNewPlayerData();
                instance.SetActivePlayerData();
            }
            return instance;
        }

    }
    /*private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        GetPlayerDataInfo();
        CreateNewPlayerData();
        SetActivePlayerData();
    }*/

    public PlayerDataInfo playerDataInfo;
    string infoPath;

    public PlayerData ActivePlayerData;
    private string savePath;

    /*
    bool needSave;
    float saveCoolTime = 1;
    float coolRemaining;
    
    private void Update()
    {
        if (coolRemaining > 0)
        {
            coolRemaining -= Time.deltaTime;
        }
        else if (needSave)
        {
            needSave = false;
            coolRemaining = saveCoolTime;
            DoSave();
        }
    }*/

    #region PlayerDataInfo


    void GetPlayerDataInfo()
    {
        infoPath = Path.Combine(Application.persistentDataPath, "playerDataInfo.json");
        //Debug.Log(infoPath);
        if (File.Exists(infoPath))
        {
            string jsonData = File.ReadAllText(infoPath);
            playerDataInfo = JsonUtility.FromJson<PlayerDataInfo>(jsonData);
            //JsonUtility.FromJsonOverwrite(infoPath, playerDataInfo);
        }
        else
        {
            Debug.Log("没有文件数据");
            CreatePlayerDataInfo();
        }
    }

    void CreatePlayerDataInfo()
    {
        playerDataInfo = new PlayerDataInfo();

        SavePlayerDataInfo();
    }

    void UpdatePlayerDataInfo(string name, bool usable)
    {
        playerDataInfo.fileNameList.Add(name);
        playerDataInfo.fileUsableList.Add(usable);

        SavePlayerDataInfo();
    }

    public void ChangePlayerDataInfo(int index, bool usable)
    {
        if (index > playerDataInfo.fileNameList.Count - 1)
        {
            return;
        }

        playerDataInfo.fileUsableList[index] = usable;

        SavePlayerDataInfo();
    }

    void SavePlayerDataInfo()
    {
        string jsonData = JsonUtility.ToJson(playerDataInfo);
        File.WriteAllText(infoPath, jsonData);
    }

    public bool PlayerDataExist()
    {
        return playerDataInfo.fileNameList.Count > 0;
    }

    public int GetFileCount()
    {
        return playerDataInfo.fileNameList.Count;
    }
    public string GetFileName(int index)
    {
        if (index > playerDataInfo.fileNameList.Count - 1)
        {
            return string.Empty;
        }
        return playerDataInfo.fileNameList[index];
    }
    public bool GetFileUsable(int index)
    {
        if (index > playerDataInfo.fileUsableList.Count - 1)
        {
            return false;
        }
        return playerDataInfo.fileUsableList[index];
    }

    public bool SameNamePlayerDataExist(string name)
    {
        foreach (var fileName in playerDataInfo.fileNameList)
        {
            if (fileName == name)
            {
                return true;
            }
        }

        return false;
    }
    #endregion


    #region PlayerData

    public void CreateNewPlayerData(string name = "default")
    {
        //nowIndex = playerDataInfo.fileNameList.Count;

        if (SameNamePlayerDataExist(name))
        {
            return;
        }

        UpdatePlayerDataInfo(name, true);

        savePath = Path.Combine(Application.persistentDataPath, name + ".json");
        ActivePlayerData = new PlayerData(name);

        //Debug.Log("NewPlayerData Create Completely.");

        Save();
    }

    public void Save()
    {
        string jsonData = JsonUtility.ToJson(ActivePlayerData);
        File.WriteAllText(savePath, jsonData);

        //Debug.Log("PlayerData Save Completely.");
    }

    public bool SetActivePlayerData(string name = "default")
    {
        savePath = Path.Combine(Application.persistentDataPath, name + ".json");
        if (File.Exists(savePath))
        {
            string jsonData = File.ReadAllText(savePath);
            ActivePlayerData = JsonUtility.FromJson<PlayerData>(jsonData);

            //Debug.Log("PlayerData Load Completely.");
            return true;
        }
        else
        {
            Debug.LogError($"Error: PlayerData \"{name}\" does not exist.");
            return false;
        }
    }

    #endregion

    public void DeletePlayerData(string name)
    {
        int index = playerDataInfo.fileNameList.IndexOf(name);
        playerDataInfo.fileUsableList.RemoveAt(index);
        playerDataInfo.fileNameList.RemoveAt(index);
        SavePlayerDataInfo();

        string path = Path.Combine(Application.persistentDataPath, name + ".json");
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
