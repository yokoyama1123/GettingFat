using UnityEngine;

public class GoalPoint : MonoBehaviour
{
    private bool finished = false;

    GameObject totalScore;

    void Start()
    {
        this.totalScore = GameObject.Find("ScoreManager");
    }

    // ぶつかった瞬間に発動
    void OnTriggerEnter(Collider other)
    {
        if (finished) return;

        // ぶつかった相手のタグが "Player" なら
        if (other.CompareTag("Player"))
        {
            Debug.Log("ゴールに衝突しました！"); // 確認用メッセージ

            DeleteAllFood();

            // ゲームマネージャーを探してクリア命令を出す
            GameClearManager manager = FindObjectOfType<GameClearManager>();
            if (manager != null)
            {
                manager.GameClear(totalScore.GetComponent<ScoreManager>().GetTotalScore()); // 2000点のダンスを踊らせる
            }

            Destroy(gameObject);
        }
    }

    void DeleteAllFood()
    {
        GameObject[] meats = GameObject.FindGameObjectsWithTag("Meat");
        GameObject[] vegetables = GameObject.FindGameObjectsWithTag("Vegetable");

        foreach (var obj in meats)
        {
            Destroy(obj);
        }

        foreach (var obj in vegetables)
        {
            Destroy(obj);
        }
    }
}