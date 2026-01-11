using UnityEngine;
using System;
using System.IO;
public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    [Header("Player Data")]
    public string PlayerName;
    public int CurrentScore;

    [Header("Game Settings")]
    public int HighScore = 0;
    public string HighScorePlayerName = "None";

    private string saveFilePath;
    private string dataDirectoryPath;
    // 保存数据的类
    [Serializable]
    private class SaveData
    {
        public int highScore;
        public string highScorePlayerName;
        public string lastPlayerName;
    }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Initialize()
    {
        
        // 设置保存路径
        SetupSavePaths();
        
        // 加载保存的数据
        LoadGameData();
        
        Debug.Log($"游戏数据管理器初始化完成");
        Debug.Log($"最高分: {HighScore} by {HighScorePlayerName}");
        Debug.Log($"保存路径: {saveFilePath}");
    }
    void SetupSavePaths()
    {
        try
        {
            // 方法1：获取当前脚本所在目录
            string scriptPath = Directory.GetCurrentDirectory();
            
            if (!string.IsNullOrEmpty(scriptPath))
            {
                // 获取脚本所在目录的父目录
                DirectoryInfo scriptDir = new DirectoryInfo(scriptPath);
                if (scriptDir.Parent != null)
                {
                    // 创建上层目录的data文件夹
                    dataDirectoryPath = Path.Combine(scriptDir.Parent.FullName, "Data");
                }
                else
                {
                    // 如果没有父目录，使用脚本目录下的data文件夹
                    dataDirectoryPath = Path.Combine(scriptPath, "Data");
                }
            }
            
            
            // 确保data文件夹存在
            if (!Directory.Exists(dataDirectoryPath))
            {
                Directory.CreateDirectory(dataDirectoryPath);
                Debug.Log($"创建数据文件夹: {dataDirectoryPath}");
            }
            
            // 设置保存文件路径
            saveFilePath = Path.Combine(dataDirectoryPath, "highscore_save.json");
        }
        catch (Exception ex)
        {
            Debug.LogError($"设置保存路径失败: {ex.Message}");
            // 备用路径：使用Application.persistentDataPath
            dataDirectoryPath = Application.persistentDataPath;
            saveFilePath = Path.Combine(dataDirectoryPath, "highscore_save.json");
        }
    }
     // 检查是否是新纪录
    public bool IsNewHighScore(int score)
    {
        return score > HighScore;
    }
    // 更新最高分
    public void UpdateHighScore(int score, string playerName)
    {
        if (score > HighScore)
        {
            HighScore = score;
            HighScorePlayerName = playerName;
            
            // 保存到文件
            SaveGameData();
            
            Debug.Log($"新纪录已保存: {playerName} - {score}");
        }
    }
    // 保存游戏数据到文件
    public void SaveGameData()
    {
        try
        {
            SaveData data = new SaveData
            {
                highScore = HighScore,
                highScorePlayerName = HighScorePlayerName,
                lastPlayerName = PlayerName
            };

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(saveFilePath, json);
            
            Debug.Log("游戏数据已保存");
        }
        catch (System.Exception e)
        {
             Debug.LogError($"保存游戏数据失败: {e.Message}");
        }
    }

    // 从文件加载游戏数据
    private void LoadGameData()
    {
        if (File.Exists(saveFilePath))
        {
            try
            {
                string json = File.ReadAllText(saveFilePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                
                HighScore = data.highScore;
                HighScorePlayerName = data.highScorePlayerName;
                
                // 加载上次使用的玩家名字
                if (!string.IsNullOrEmpty(data.lastPlayerName))
                {
                    PlayerName = data.lastPlayerName;
                }
                
                Debug.Log("游戏数据加载成功");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"加载游戏数据失败: {e.Message}");
                SetDefaultData();
            }
        }
        else
        {
            Debug.Log("没有找到保存文件，使用默认数据");
            SetDefaultData();
        }
    }
    // 设置默认数据
    private void SetDefaultData()
    {
        HighScore = 0;
        HighScorePlayerName = "None";
        PlayerName = "Player";
    }

}
