using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("追従設定")]
    [SerializeField] private Transform target; // 追いかける対象（Player）
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -8); // プレイヤーとの距離（X, Y, Z）
    [SerializeField] private float smoothSpeed = 0.125f; // カメラがついてくる滑らかさ（0〜1）

    // LateUpdateは、Playerの移動処理(Update)がすべて終わった後に呼ばれるので
    // ガタつき（ジッター）を防ぐことができます。
    void LateUpdate()
    {
        if (target == null) return;

        // 1. カメラが移動すべき目標地点を計算
        // targetの現在位置 + 設定した距離(offset)
        Vector3 desiredPosition = target.position + offset;

        // 2. 現在地から目標地点まで、少し遅れて滑らかに移動する（Lerp機能）
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // 3. カメラの位置を更新
        transform.position = smoothedPosition;

        // 4. 常にプレイヤーの方を向く（これを入れるとカメラの角度調整が楽になります）
        transform.LookAt(target);
    }
}