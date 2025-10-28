using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }
    
    [Header("UI Settings")]
    public TextMeshProUGUI ScoreText;
    
    [Header("Score Settings")]
    public int CurrentScore = 0;
    
    void Awake()
    {
        // Создаем синглтон
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Каждый кадр обновляем текст на экране
        if (ScoreText != null)
        {
            ScoreText.text = "" + CurrentScore;
        }
    }

    public void AddCoins(int amount)
    {
        CurrentScore += amount;
        Debug.Log($"Монет собрано: {CurrentScore}");
    }

    public int GetTotalCoins()
    {
        return CurrentScore;
    }

    public void ResetCoins()
    {
        CurrentScore = 0;
    }
}
