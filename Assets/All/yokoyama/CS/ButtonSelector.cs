using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonSelector : MonoBehaviour
{
    [Header("ボタン設定")]
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    [Header("選択色")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color normalColor = Color.white;

    private int currentSelection = 0; // 0: 左ボタン, 1: 右ボタン
    private bool canInput = true;
    private float inputDelay = 0.2f;
    private float lastInputTime;

    void Start()
    {
        // 初期選択状態の設定
        UpdateButtonSelection();

        // ボタンクリックイベントの設定
        if (leftButton != null)
            leftButton.onClick.AddListener(() => ExecuteSelectedButton(0));
        if (rightButton != null)
            rightButton.onClick.AddListener(() => ExecuteSelectedButton(1));
    }

    void Update()
    {
        // 入力クールダウンチェック
        if (Time.time - lastInputTime < inputDelay)
            return;

        HandleKeyboardInput();
    }

    void HandleKeyboardInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(horizontal) > 0.5f)
        {
            if (horizontal > 0) // 右キー
            {
                currentSelection = 1;
                lastInputTime = Time.time;
            }
            else if (horizontal < 0) // 左キー
            {
                currentSelection = 0;
                lastInputTime = Time.time;
            }

            UpdateButtonSelection();
        }

        // Enterキーまたはスペースキーで実行
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            ExecuteSelectedButton(currentSelection);
        }
    }

    void UpdateButtonSelection()
    {
        // ボタンの色を更新して選択状態を視覚化
        if (leftButton != null)
        {
            var leftColors = leftButton.colors;
            leftColors.normalColor = (currentSelection == 0) ? selectedColor : normalColor;
            leftButton.colors = leftColors;
        }

        if (rightButton != null)
        {
            var rightColors = rightButton.colors;
            rightColors.normalColor = (currentSelection == 1) ? selectedColor : normalColor;
            rightButton.colors = rightColors;
        }

        // 必要に応じてEventSystemの選択状態も更新
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                currentSelection == 0 ? leftButton.gameObject : rightButton.gameObject
            );
        }
    }

    void ExecuteSelectedButton(int buttonIndex)
    {
        Button targetButton = buttonIndex == 0 ? leftButton : rightButton;

        if (targetButton != null)
        {
            // ボタンのクリックイベントを実行
            targetButton.onClick.Invoke();

            // ボタンにアタッチされたスクリプトを取得して実行
            ExecuteButtonScript(targetButton.gameObject);
        }
    }

    void ExecuteButtonScript(GameObject buttonObject)
    {
        // ボタンにアタッチされたスクリプトを取得して実行
        var scripts = buttonObject.GetComponents<MonoBehaviour>();

        foreach (var script in scripts)
        {
            // IButtonExecutableインターフェースを実装しているスクリプトを探す
            if (script is IButtonExecutable executable)
            {
                executable.OnButtonExecute();
                break;
            }
        }

        // または、特定のスクリプトを直接呼び出す
        /*
        var buttonAction = buttonObject.GetComponent<YourButtonScript>();
        if (buttonAction != null)
        {
            buttonAction.ExecuteAction();
        }
        */
    }
}

// ボタン実行用のインターフェース
public interface IButtonExecutable
{
    void OnButtonExecute();
}
