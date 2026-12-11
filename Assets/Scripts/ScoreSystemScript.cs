using TMPro;
using UnityEngine;

public class ScoreSystemScript : MonoBehaviour
{
    public static ScoreSystemScript Instance;
    
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = score.ToString();
        finalScoreText.text = $"Score: {score}";
    }

    public void AddScore(int points)
    {
        score += points;
    }
    
    public void LoseScore(int points)
    {
        score -= points;
    }
}
