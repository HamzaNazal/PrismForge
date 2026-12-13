using TMPro;
using UnityEngine;

public class ScoreSystemScript : MonoBehaviour
{
    public static ScoreSystemScript Instance;
    
    public int score = 0;
    public int highScore = 0;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        highScore = PlayerPrefs.GetInt("HighScore");
        UpdateHighScoreUI();
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = score.ToString();
        finalScoreText.text = $"Score: {score}";

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            UpdateHighScoreUI();
        }
    }

    public void AddScore(int points)
    {
        score += points;
    }

    void UpdateHighScoreUI()
    {
        highScoreText.text = $"Best: {highScore}";
    }
}
