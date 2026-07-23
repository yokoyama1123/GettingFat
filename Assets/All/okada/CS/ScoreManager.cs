using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText; // プレイ中スコア表示

    private int totalScore = 0;
    public int TotalScore => totalScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int value)
    {
        totalScore += value;
        if (totalScore < 0) totalScore = 0;

        Debug.Log($"[Score] +{value} → 合計: {totalScore}");
        UpdateScoreUI();
    }

    public void ResetScore()
    {
        totalScore = 0;
        Debug.Log("[Score] Reset");
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE : {totalScore}";
        }
    }

    public int GetTotalScore()
    {
        return totalScore;
    }
}