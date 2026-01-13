using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class PlayerDataInfo
{
    public string[] fileNameList;
    public bool[] fileUsableList;

    public PlayerDataInfo()
    {
        fileNameList = new string[5];
        fileUsableList = new bool[5];
    }
}


public class PlayerDataManager
{
    private static PlayerDataManager instance;
    public static PlayerDataManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new PlayerDataManager();
                instance.GetPlayerDataInfo();
            }
            return instance;
        }

    }

    public PlayerDataInfo playerDataInfo;
    string infoPath;

    private PlayerData[] playerDatas;
    public PlayerData ActivePlayerData;
    private string savePath;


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

    void UpdatePlayerDataInfo(string name, bool usable, int index)
    {
        //playerDataInfo.fileNameList.Add(name);
        //playerDataInfo.fileUsableList.Add(usable);
        playerDataInfo.fileNameList[index] = name;
        playerDataInfo.fileUsableList[index] = usable;

        SavePlayerDataInfo();
    }


    void SavePlayerDataInfo()
    {
        string jsonData = JsonUtility.ToJson(playerDataInfo);
        File.WriteAllText(infoPath, jsonData);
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


    public void CreateNewPlayerData(string name, int index)
    {
        //nowIndex = playerDataInfo.fileNameList.Count;
        /*
        if (SameNamePlayerDataExist(name))
        {
            return;
        }
        */

        if (index >= 5)
        {
            Debug.LogWarning("超出存档数量限制");
            return;
        }

        UpdatePlayerDataInfo(name, true, index);

        savePath = Path.Combine(Application.persistentDataPath, name + ".json");
        ActivePlayerData = new PlayerData(name);

        Debug.Log("创建新存档：" + name);

        Save();
    }

    public void Save()
    {
        if (ActivePlayerData == null)
        {
            Debug.LogWarning("ActivePlayerData is null");
            return;
        }
        string jsonData = JsonUtility.ToJson(ActivePlayerData);
        File.WriteAllText(savePath, jsonData);

        Debug.Log(">>>>>> PlayerData Save Completely.");
    }

    public bool SetActivePlayerData(int index)
    {
        if (PlayerDataExist(index))
        {
            string name = playerDataInfo.fileNameList[index];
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
        else return false;
    }

    #endregion


    public void ChangePlayerDataInfo(int index, bool usable)
    {
        if (!PlayerDataExist(index))
        {
            return;
        }

        playerDataInfo.fileUsableList[index] = usable;

        SavePlayerDataInfo();
    }
    public void DeletePlayerData(int index)
    {
        string name = playerDataInfo.fileNameList[index];

        string path = Path.Combine(Application.persistentDataPath, name + ".json");
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.LogWarning("删除存档" + (index + 1));
        }
        else
        {
            Debug.LogWarning("无法删除存档" + (index + 1) + "，因为存档不存在");
        }

        playerDataInfo.fileNameList[index] = "";
        playerDataInfo.fileUsableList[index] = false;
        SavePlayerDataInfo();

    }



    public bool PlayerDataExist(int index)
    {
        return playerDataInfo.fileNameList[index] != null && playerDataInfo.fileNameList[index] != "";
    }

    public bool GetDataUsable(int index)
    {
        if (!PlayerDataExist(index))
        {
            return false;
        }
        return playerDataInfo.fileUsableList[index];
    }


    public PlayerData GetPlayerDatas(int index)
    {
        PlayerData playerData;
        string name;

        name = playerDataInfo.fileNameList[index];
        savePath = Path.Combine(Application.persistentDataPath, name + ".json");
        if (File.Exists(savePath))
        {
            string jsonData = File.ReadAllText(savePath);
            playerData = JsonUtility.FromJson<PlayerData>(jsonData);

        }
        else
        {
            Debug.LogWarning($"Error: PlayerData at {index} does not exist.");
            playerData = null;
        }

        return playerData;

    }

}
