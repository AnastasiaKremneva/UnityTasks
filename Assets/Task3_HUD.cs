using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Task3_HUD : MonoBehaviour
{
    public TMPro.TextMashProUGUI scoreText;

   void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            UpdateScore(GameManager.Instance.Score);
        }
    }

    void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        } 
        Debug.Log("Score Update" + score); 
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
        } 
    }    
}
