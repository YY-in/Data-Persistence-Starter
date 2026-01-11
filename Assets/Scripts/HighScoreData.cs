using UnityEngine;
using System;

[Serializable]
public class HighScoreData
{
    public int score = 0;
    public string playerName = "Player";

    public HighScoreData(int score, string playerName)
    {
        this.score = score;
        this.playerName = playerName;
    }
    
    // 空构造函数用于序列化
    public HighScoreData() { }
}
