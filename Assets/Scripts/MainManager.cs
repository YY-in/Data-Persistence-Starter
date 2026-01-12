using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    [Header("Game Objects")]

    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    [Header("UI References")]
    public Text ScoreText;
    public Text HighScoreText; // 新增：显示最高分

    public GameObject GameOverText;

    private bool m_Started = false;
    private int m_Points;

    private bool m_GameOver = false;
    private bool isNewHighScore = false;


    // Start is called before the first frame update
    void Start()
    {
        // 确保 GameDataManager 存在
        EnsureGameDataManager();

        // 初始化UI
        UpdateHighScoreDisplay();

        // 生成砖块
        GenerateBricks();
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                GameDataManager.Instance.CurrentScore = 0;
                UpdateHighScoreDisplay();
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        string playerName = GameDataManager.Instance.PlayerName;
        ScoreText.text = $"{playerName}'s Score : {m_Points}";
        GameDataManager.Instance.CurrentScore = m_Points;
        // 检查是否接近或打破最高分
        CheckScoreProgress();
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);
        CheckForNewHighScore();
        UpdateHighScoreDisplay();
    }

    void EnsureGameDataManager()
    {
        // 如果 GameDataManager 不存在，创建它
        if (GameDataManager.Instance == null)
        {
            GameObject gameDataManager = new GameObject("GameDataManager");
            gameDataManager.AddComponent<GameDataManager>();
            DontDestroyOnLoad(gameDataManager);
        }
    }


    void GenerateBricks()
    {
        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }
    void CheckScoreProgress()
    {
        if (GameDataManager.Instance == null) return;
        
        // 如果分数超过最高分，改变颜色提示
        if (m_Points > GameDataManager.Instance.HighScore)
        {
            if (ScoreText != null)
                ScoreText.color = Color.yellow; // 新纪录提示颜色
        }
    }
    
    void UpdateHighScoreDisplay()
    {
        if (HighScoreText != null && GameDataManager.Instance != null)
        {
            HighScoreText.text = $"Best: {GameDataManager.Instance.HighScore} by {GameDataManager.Instance.HighScorePlayerName}";
        }
    }
    void CheckForNewHighScore()
    {
        if (GameDataManager.Instance == null) return;

        isNewHighScore = GameDataManager.Instance.IsNewHighScore(m_Points);

        if (isNewHighScore)
        {
            SaveHighScore();
        }

    }

    void SaveHighScore()
    {
        if (GameDataManager.Instance == null) return;

        string playerName = GameDataManager.Instance.PlayerName;

        // 保存新纪录
        GameDataManager.Instance.UpdateHighScore(m_Points, playerName);
        UpdateHighScoreDisplay();
        Debug.Log($"最高分已保存: {playerName} - {m_Points}");

    }
}
