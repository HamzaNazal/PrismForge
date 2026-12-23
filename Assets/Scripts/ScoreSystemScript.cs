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
    
    public bool death = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        if (GameColors.currentDifficultyIndex == 0) { highScore = PlayerPrefs.GetInt("EasyHighScore"); }
        else if (GameColors.currentDifficultyIndex == 1) { highScore = PlayerPrefs.GetInt("MediumHighScore"); }
        else if (GameColors.currentDifficultyIndex == 2) { highScore = PlayerPrefs.GetInt("HardHighScore"); }
        UpdateHighScoreUI();
    }

    // Update is called once per frame
    void Update()
    { 
        if (!death) {scoreText.text = score.ToString(); }
        else {scoreText.text = "0"; }
        
        finalScoreText.text = $"Score: {score}";

        if (score > highScore)
        {
            highScore = score;
            if (GameColors.currentDifficultyIndex == 0) { PlayerPrefs.SetInt("EasyHighScore", highScore); }
            else if (GameColors.currentDifficultyIndex == 1) { PlayerPrefs.SetInt("MediumHighScore", highScore); }
            else if (GameColors.currentDifficultyIndex == 2) { PlayerPrefs.SetInt("HardHighScore", highScore); }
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
