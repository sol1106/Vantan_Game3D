using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// カメラ管理クラス<br/>
/// UpdDate：2026/12/28
/// </summary>
public class CameraManager : MonoBehaviour {
    // =====================
    //
    // メンバ変数
    // 
    // =====================
    [Header("追従対象 & 距離")]
    [SerializeField] Transform targetTr;                                            // 追従対象の座標データ
    [SerializeField] float distance = 5.0f;                                           // 追従対象からの距離
    [SerializeField] Vector2 offset = new Vector2(0.5f, 0.0f);       // 画面上のオフセット（肩越し視点用）

    [Header("感度 & 制限値")]
    [SerializeField] float sensitivityX = 0.1f;       // マウス・スティック感度（X軸）
    [SerializeField] float sensitivityY = 0.1f;       // マウス・スティック感度（Y軸）
    [SerializeField] float minPitch = -30.0f;       // 見下ろしの限界角度
    [SerializeField] float maxPitch = 60.0f;        // 見上げの限界角度

    [Header("補間時間"), SerializeField] float smoothTime = 0.05f;
    [Header("カーソルロック使用フラグ"), SerializeField] bool isUseCursorLock = false;

    float currentYaw, currentPitch;      // 現在の回転角度(Y軸周り, X軸周り)
    float targetYaw, targetPitch;           // 目標回転角度(Y軸周り, X軸周り)

    Vector2 lookInput;      // 入力値取得用


    // =====================
    //
    // メソッド
    // 
    // =====================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        // 初期回転量を現在のカメラの角度から取得
        Vector3 angles = transform.eulerAngles;
        targetYaw = currentYaw = angles.y;
        targetPitch = currentPitch = angles.x;
    }

    void LateUpdate() {
        // 追従対象の座標データがアタッチされていない場合は、これ以降の処理は行わない
        if (targetTr == null) return;

        // カーソルロック(※使用したい場合はフラグをオンにする)
        if (isUseCursorLock) {
            // ゲーム画面でのみ、カーソルロックを行う
            if (GameManager.Instance != null && GameManager.Instance.isGame && !GameManager.Instance.isGameClear) {
                ExecuteCursorLock(CursorLockMode.Locked);
            } else {
                ExecuteCursorLock(CursorLockMode.None);
            }
        }

        // 入力値を乗算して目標回転角度を更新
        targetYaw += lookInput.x * sensitivityX;
        targetPitch -= lookInput.y * sensitivityY;

        // 上下の首振り角度制限
        targetPitch = Mathf.Clamp(targetPitch, minPitch, maxPitch);

        // 補間処理
        currentYaw = Mathf.LerpAngle(currentYaw, targetYaw, Time.deltaTime / smoothTime);
        currentPitch = Mathf.LerpAngle(currentPitch, targetPitch, Time.deltaTime / smoothTime);

        // 回転情報（Quaternion）の作成
        Quaternion rot = Quaternion.Euler(currentPitch, currentYaw, 0.0f);

        // 追従対象のオブジェクトの位置座標からのオフセット計算（距離 + 肩越しオフセット）
        Vector3 targetPos = targetTr.position;
        Vector3 localOffset = new Vector3(offset.x, offset.y, -distance);
        Vector3 disiredPos = targetPos + (rot * localOffset);

        // 座標データへの適用
        transform.rotation = rot;
        transform.position = disiredPos;
    }

    // ==================================
    //
    // 5. キャラを動かしてみよう！
    //                          カメラ入力を受け取る関数 記述部
    //
    // ==================================
    // ↓↓↓ここから

    // ↑↑↑ここまで

#if false
    /// <summary>
    /// Input Systemからカメラ入力が送られてきた時に呼び出されるメソッド
    /// </summary>
    public void OnLook(InputAction.CallbackContext context) {
        lookInput = context.ReadValue<Vector2>();
    }
#endif

    /// <summary>
    /// カーソルロックを行うメソッド
    /// </summary>
    /// <param name="mode">カーソルロックのモード</param>
    public void ExecuteCursorLock(CursorLockMode mode) {
        Cursor.lockState = mode;
        if (mode == CursorLockMode.Locked) Cursor.visible = false;
        else Cursor.visible = true;
    }
}
