using GettingFat.Food;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("コンポーネント")]
    [SerializeField] private Animator animator;

    [Header("移動設定")]
    [SerializeField] private float forwardSpeed = 5f; // 前進スピード
    [SerializeField] private float xLimit = 4f;       // 横移動の制限範囲

    [Header("【重要】横移動の可変スピード設定")]
    [SerializeField] private float maxLateralSpeed = 5.0f; // 痩せている時の横移動（速い）
    [SerializeField] private float minLateralSpeed = 1.0f;  // 太っている時の横移動（遅い）

    // 現在適用されている横移動スピード（確認用）
    [SerializeField] private float currentLateralSpeed;

    [Header("体型設定")]
    [SerializeField] private float currentFatness = 1.0f;
    [SerializeField] private float fatGain = 0.2f;   // 肉1個での増加量
    [SerializeField] private float weightLoss = 0.2f;// 野菜1個での減少量
    [SerializeField] private float minScale = 0.8f;  // 一番痩せている時のサイズ
    [SerializeField] private float maxScale = 3.0f;  // 一番太っている時のサイズ

    [Header("アクション設定")]
    [SerializeField] private float rollThreshold = 1.5f;

    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();

        // 初期サイズとスピードを適用
        UpdateBodySize();
    }

    void Update()
    {
        HandleMovement();

        // 走るアニメーション
        if (animator != null)
        {
            animator.SetBool("IsRunning", forwardSpeed > 0);
        }
    }

    void HandleMovement()
    {
        // 前進
        //transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        // 横移動（ここで計算済みの currentLateralSpeed を使う）
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector3 newPosition = transform.position + Vector3.right * horizontalInput * currentLateralSpeed * Time.deltaTime;

        // 移動制限
        newPosition.x = Mathf.Clamp(newPosition.x, -xLimit, xLimit);
        transform.position = newPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        // FoodPickupが付いてる物だけ食べる
        FoodPickup pickup = other.GetComponent<FoodPickup>();
        if (pickup == null) return;

        FoodData food = pickup.Food;
        if (food == null) return;

        // SE 再生
        if (food.eatSE != null)
        {
            AudioSource.PlayClipAtPoint(food.eatSE, transform.position, food.eatSEVolume);
        }

        // スコア計算
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(food.scoreValue);
        }

        if (other.CompareTag("Meat"))
        {
            ChangeBodySize(fatGain);      // 太る
            Destroy(other.gameObject);
            CheckAndRoll();
        }
        else if (other.CompareTag("Vegetable"))
        {
            ChangeBodySize(-weightLoss);  // 痩せる
            Destroy(other.gameObject);
            CheckAndRoll();
        }
    }

    void CheckAndRoll()
    {
        // Debug.Log($"現在の太さ: {currentFatness} / 回転条件: {rollThreshold}");

        if (currentFatness >= rollThreshold)
        {
            if (animator != null)
            {
                // ここではトリガー制御だけ（回転アニメーション自体はAnimator側で管理）
                animator.SetTrigger("DoRoll");
            }
        }
    }

    void ChangeBodySize(float amount)
    {
        currentFatness += amount;
        currentFatness = Mathf.Clamp(currentFatness, minScale, maxScale);
        UpdateBodySize();
    }

    // ★ここでサイズ変更と一緒に「スピード」も更新します
    void UpdateBodySize()
    {
        // 1. 見た目のサイズ変更
        // Y軸（高さ）は固定、XとZを変える
        transform.localScale = new Vector3(currentFatness, 1f, currentFatness);

        // 2. スピードの計算
        // 現在の太さが、minScale(痩せ) と maxScale(デブ) の間の「どの辺りか(0.0〜1.0)」を計算
        // 0.0 = 一番痩せてる, 1.0 = 一番太ってる
        float t = Mathf.InverseLerp(minScale, maxScale, currentFatness);

        // その割合を使ってスピードを決める
        // 痩せてる(t=0)なら maxLateralSpeed、太ってる(t=1)なら minLateralSpeed になる
        currentLateralSpeed = Mathf.Lerp(maxLateralSpeed, minLateralSpeed, t);

        // デバッグログ（確認したければコメントアウトを外す）
        // Debug.Log($"太さ: {currentFatness} -> 横スピード: {currentLateralSpeed}");
    }
}