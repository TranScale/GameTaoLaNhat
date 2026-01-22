using UnityEngine;
using TMPro; 
public class ScoreManager : MonoBehaviour
{
    [Header("Cài đặt")]
    public Transform player;          
    public TextMeshProUGUI scoreText;      
    public TextMeshProUGUI highScoreText; 
    public TextMeshProUGUI BonusScoreText;

    private float startX;
    public float currentScore;
    private float highScore;
    public float bonusScore;

    void Start()
    {
        if (player != null)
        {
            startX = player.position.x;
        }

        highScore = PlayerPrefs.GetFloat("HighScore", 0);
        UpdateHighScoreUI();
    }

    void Update()
    {
        if (player == null) return;
        float distance = player.position.x - startX;

        if (distance < 0) distance = 0; 

        currentScore = distance;
        scoreText.text = "SCORE: " + Mathf.FloorToInt(currentScore).ToString();

        if (currentScore > highScore)
        {
            highScore = currentScore;
            UpdateHighScoreUI();
            PlayerPrefs.SetFloat("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }


    public void AddScore(int amount)
    {
        bonusScore += amount;
        BonusScoreText.text = "CANDY: " + Mathf.FloorToInt(bonusScore).ToString();
    }


    void UpdateHighScoreUI()
    {
        highScoreText.text = "BEST SCORE\n" + Mathf.FloorToInt(highScore).ToString();
    }
}