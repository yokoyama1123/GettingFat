using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameClearManager : MonoBehaviour
{
    [Header("【カメラ設定】")]
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private GameObject resultCamera;
    [SerializeField] private float rotateDuration = 2.0f;

    [Header("【カメラ距離設定（追加）】")]
    [SerializeField] private float cameraDistance = 3.0f; // プレイヤーからの距離（3メートル）
    [SerializeField] private float cameraHeight = 1.0f;   // カメラの高さ（1メートル）

    [Header("【UI設定】")]
    [SerializeField] private GameObject resultUIPanel;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button titleButton;

    [Header("【選択色設定】")]
    [SerializeField] private Color selectedButtonColor = new Color(1f, 0.8f, 0.2f, 1f); // オレンジ色
    [SerializeField] private Color normalButtonColor = Color.white;
    [SerializeField] private Color textSelectedColor = Color.black;
    [SerializeField] private Color textNormalColor = Color.white;

    [Header("【シーン名設定】")]
    [SerializeField] private string titleSceneName = "TitleScene";

    // 内部変数
    private Animator playerAnimator;
    private MonoBehaviour playerMoveScript;
    private Rigidbody playerRb;
    private Transform playerTransform;
    private bool isResultUIShown = false;
    private Button currentSelectedButton;
    private ColorBlock retryButtonOriginalColors;
    private ColorBlock titleButtonOriginalColors;
    private Text retryButtonText;
    private Text titleButtonText;
    private Color retryTextOriginalColor;
    private Color titleTextOriginalColor;

    void Start()
    {
        // ボタンの元の色とテキストを保存
        if (retryButton != null)
        {
            retryButtonOriginalColors = retryButton.colors;
            retryButtonText = retryButton.GetComponentInChildren<Text>();
            if (retryButtonText != null)
                retryTextOriginalColor = retryButtonText.color;
        }

        if (titleButton != null)
        {
            titleButtonOriginalColors = titleButton.colors;
            titleButtonText = titleButton.GetComponentInChildren<Text>();
            if (titleButtonText != null)
                titleTextOriginalColor = titleButtonText.color;
        }
    }

    void Update()
    {
        // UIが表示されている時だけ入力を監視
        if (isResultUIShown)
        {
            // スペースキーで選択中のボタンを実行
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ExecuteSelectedButton();
            }

            // 左右キーで選択中のボタンを変更
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                SelectNextButton();
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                SelectPreviousButton();
            }

            // 選択中のボタンを追跡
            TrackSelectedButton();
        }
    }

    void TrackSelectedButton()
    {
        if (EventSystem.current == null ||
            EventSystem.current.currentSelectedGameObject == null)
            return;

        GameObject selected = EventSystem.current.currentSelectedGameObject;
        Button button = selected.GetComponent<Button>();

        if (button != null && button != currentSelectedButton)
        {
            // 前のボタンの色を元に戻す
            if (currentSelectedButton != null)
            {
                ResetButtonColor(currentSelectedButton);
            }

            // 新しいボタンの色を変更
            currentSelectedButton = button;
            HighlightButton(button);
        }
    }

    void HighlightButton(Button button)
    {
        if (button == null) return;

        ColorBlock colors = button.colors;

        // 選択色に変更
        colors.normalColor = selectedButtonColor;
        colors.highlightedColor = Color.Lerp(selectedButtonColor, Color.white, 0.2f);
        colors.selectedColor = selectedButtonColor;
        colors.pressedColor = Color.Lerp(selectedButtonColor, Color.black, 0.2f);

        button.colors = colors;

        // テキストの色も変更
        Text buttonText = button.GetComponentInChildren<Text>();
        if (buttonText != null)
        {
            buttonText.color = textSelectedColor;
        }
    }

    void ResetButtonColor(Button button)
    {
        if (button == null) return;

        if (button == retryButton)
        {
            button.colors = retryButtonOriginalColors;
            if (retryButtonText != null)
                retryButtonText.color = retryTextOriginalColor;
        }
        else if (button == titleButton)
        {
            button.colors = titleButtonOriginalColors;
            if (titleButtonText != null)
                titleButtonText.color = titleTextOriginalColor;
        }
        else
        {
            // デフォルトの白色に戻す
            ColorBlock colors = button.colors;
            colors.normalColor = normalButtonColor;
            colors.highlightedColor = Color.white;
            colors.selectedColor = normalButtonColor;
            button.colors = colors;

            // テキストの色を元に戻す
            Text buttonText = button.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.color = textNormalColor;
            }
        }
    }

    void SelectNextButton()
    {
        if (!isResultUIShown) return;

        if (currentSelectedButton == retryButton && titleButton != null && titleButton.interactable)
        {
            // リトライ → タイトル
            SwitchToButton(titleButton);
        }
    }

    void SelectPreviousButton()
    {
        if (!isResultUIShown) return;

        if (currentSelectedButton == titleButton && retryButton != null && retryButton.interactable)
        {
            // タイトル → リトライ
            SwitchToButton(retryButton);
        }
    }

    void SwitchToButton(Button newButton)
    {
        // 前のボタンの色をリセット
        if (currentSelectedButton != null)
        {
            ResetButtonColor(currentSelectedButton);
        }

        // 新しいボタンを選択
        newButton.Select();
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(newButton.gameObject);
        }

        // 色をハイライト
        HighlightButton(newButton);
        currentSelectedButton = newButton;
    }

    public void GameClear(int score)
    {
        // EventSystemを確認
        EnsureEventSystemExists();

        // プレイヤーを探す
        GameObject realPlayer = GameObject.FindGameObjectWithTag("Player");
        if (realPlayer != null)
        {
            playerTransform = realPlayer.transform;
            playerAnimator = realPlayer.GetComponent<Animator>();
            playerRb = realPlayer.GetComponent<Rigidbody>();
            playerMoveScript = realPlayer.GetComponent("PlayerController") as MonoBehaviour;
        }

        // プレイヤー制御を停止
        if (playerMoveScript != null) playerMoveScript.enabled = false;
        if (playerRb != null) playerRb.isKinematic = true;

        // 最初はUIを隠しておく
        if (resultUIPanel != null) resultUIPanel.SetActive(false);

        // ボタンの色をリセット
        if (retryButton != null) ResetButtonColor(retryButton);
        if (titleButton != null) ResetButtonColor(titleButton);
        currentSelectedButton = null;

        // UI表示フラグをリセット
        isResultUIShown = false;

        StartCoroutine(CameraPerformanceSequence(score));
    }

    IEnumerator CameraPerformanceSequence(int score)
    {
        // プレイヤーのTransformが必要
        if (playerTransform == null)
        {
            Debug.LogError("プレイヤーのTransformが見つかりません");
            yield break;
        }

        // --- A. スタート地点とゴール地点の計算（ここを修正！） ---

        // 1. スタート時のオフセット
        Vector3 startOffset = mainCamera.transform.position - playerTransform.position;

        // 2. ゴール地点のオフセット（修正版）
        // ★TransformPointは使いません（体のサイズで距離が変わってしまうため）

        // プレイヤーの正面方向(forward)に 一定距離(cameraDistance) 進んだ場所を計算
        Vector3 targetWorldPos = playerTransform.position
                               + (playerTransform.forward * cameraDistance)
                               + (Vector3.up * cameraHeight);

        // プレイヤーから見たゴールのオフセット
        Vector3 endOffset = targetWorldPos - playerTransform.position;


        // --- B. 計算用パラメータの準備 ---

        float startAngle = Mathf.Atan2(startOffset.x, startOffset.z) * Mathf.Rad2Deg;
        float startDist = new Vector3(startOffset.x, 0, startOffset.z).magnitude;
        float startHeight = startOffset.y;

        float endAngle = Mathf.Atan2(endOffset.x, endOffset.z) * Mathf.Rad2Deg;
        float endDist = new Vector3(endOffset.x, 0, endOffset.z).magnitude;
        float endHeight = endOffset.y;

        float angleDiff = Mathf.DeltaAngle(startAngle, endAngle);
        float targetAngleAbsolute = startAngle + angleDiff;

        // カメラ切り替え
        resultCamera.transform.position = mainCamera.transform.position;
        resultCamera.transform.rotation = mainCamera.transform.rotation;
        mainCamera.SetActive(false);
        resultCamera.SetActive(true);

        // --- C. カメラ移動演出 ---
        float timer = 0f;
        while (timer < rotateDuration)
        {
            timer += Time.deltaTime;
            float t = timer / rotateDuration;
            float smoothT = t * t * (3f - 2f * t);

            float currentAngle = Mathf.Lerp(startAngle, targetAngleAbsolute, smoothT);
            float currentDist = Mathf.Lerp(startDist, endDist, smoothT);
            float currentHeight = Mathf.Lerp(startHeight, endHeight, smoothT);

            float x = Mathf.Sin(currentAngle * Mathf.Deg2Rad) * currentDist;
            float z = Mathf.Cos(currentAngle * Mathf.Deg2Rad) * currentDist;

            Vector3 currentOffset = new Vector3(x, currentHeight, z);
            resultCamera.transform.position = playerTransform.position + currentOffset;
            resultCamera.transform.LookAt(playerTransform.position + Vector3.up * 1.2f);
            yield return null;
        }

        // --- D. カメラ位置確定（修正） ---
        // ★ここも修正：計算しておいた絶対座標(targetWorldPos)を使います
        resultCamera.transform.position = targetWorldPos;
        resultCamera.transform.LookAt(playerTransform.position + Vector3.up * 1.2f);

        // --- ダンス開始 ---
        int danceRank = CheckRank(score);
        if (playerAnimator != null)
        {
            playerAnimator.SetInteger("ResultDanceType", danceRank);
        }

        // UIを表示
        yield return new WaitForSeconds(0.5f);
        ShowResultUI();
    }

    void ShowResultUI()
    {
        if (resultUIPanel != null)
        {
            resultUIPanel.SetActive(true);
            isResultUIShown = true;

            StartCoroutine(SelectButtonDelayed());
        }
        else
        {
            Debug.LogWarning("Result UI Panelが設定されていません");
        }
    }

    IEnumerator SelectButtonDelayed()
    {
        // 現在の選択をクリア
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        // 1フレーム待機（UIの更新を待つ）
        yield return null;

        if (retryButton != null && retryButton.interactable)
        {
            retryButton.Select();

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
            }

            // 選択色を適用
            HighlightButton(retryButton);
            currentSelectedButton = retryButton;

            Debug.Log("リトライボタンを選択状態にしました");
        }
        else
        {
            Debug.LogWarning("リトライボタンが設定されていないか、無効です");
        }
    }

    void ExecuteSelectedButton()
    {
        if (!isResultUIShown || currentSelectedButton == null)
        {
            Debug.LogWarning("UIが表示されていないか、ボタンが選択されていません");
            return;
        }

        if (currentSelectedButton.interactable)
        {
            Debug.Log($"ボタンを実行: {currentSelectedButton.gameObject.name}");

            // ボタン押下時の視覚的フィードバック
            StartCoroutine(ButtonPressEffect(currentSelectedButton));

            // クリック実行（少し遅らせて視覚的フィードバックを確認）
            StartCoroutine(InvokeButtonClickDelayed(currentSelectedButton));
        }
        else
        {
            Debug.LogWarning("選択中のボタンは無効です");
        }
    }

    IEnumerator ButtonPressEffect(Button button)
    {
        if (button == null) yield break;

        ColorBlock colors = button.colors;
        Color originalColor = colors.normalColor;

        // 押下色（少し暗くする）
        colors.normalColor = Color.Lerp(originalColor, Color.black, 0.3f);
        button.colors = colors;

        yield return new WaitForSeconds(0.1f);

        // 元の色に戻す
        colors.normalColor = originalColor;
        button.colors = colors;
    }

    IEnumerator InvokeButtonClickDelayed(Button button)
    {
        yield return new WaitForSeconds(0.15f);
        button.onClick.Invoke();
    }

    // ボタンから呼び出す機能：リトライ
    public void OnRetryPressed()
    {
        Debug.Log("リトライボタンが押されました");
        // フェードアウト演出などを入れるとより良い
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ボタンから呼び出す機能：タイトルへ
    public void OnTitlePressed()
    {
        Debug.Log("タイトルボタンが押されました");
        SceneManager.LoadScene(titleSceneName);
    }

    int CheckRank(int finalScore)
    {
        if (finalScore >= 3000) return 3;
        if (finalScore >= 2000) return 2;
        if (finalScore >= 1000) return 1;
        return 0;
    }

    void EnsureEventSystemExists()
    {
        // EventSystemがなければ作成
        if (FindObjectOfType<EventSystem>() == null)
        {
            Debug.Log("EventSystemを作成します");

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        // StandaloneInputModuleの設定を確認
        StandaloneInputModule inputModule = FindObjectOfType<StandaloneInputModule>();
        if (inputModule != null)
        {
            Debug.Log($"Input Module設定 - Submit: '{inputModule.submitButton}', Horizontal: '{inputModule.horizontalAxis}'");
        }
    }

    // デバッグ用：Inspectorでの確認
    void OnValidate()
    {
        // 選択色のプレビュー
        if (retryButton != null)
        {
            // エディタ上でのみ色を変更（プレビュー用）
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Image retryImage = retryButton.GetComponent<Image>();
                if (retryImage != null)
                {
                    // 選択色のプレビュー用（実際の実行時とは別）
                    retryImage.color = normalButtonColor;
                }
            }
#endif
        }
    }

    // シーン終了時のクリーンアップ
    void OnDestroy()
    {
        // ボタンの色を元に戻す
        if (retryButton != null && retryButtonText != null)
        {
            retryButtonText.color = retryTextOriginalColor;
        }
        if (titleButton != null && titleButtonText != null)
        {
            titleButtonText.color = titleTextOriginalColor;
        }
    }
}