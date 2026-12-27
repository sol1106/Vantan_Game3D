using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤー制御クラス <br/>
/// UpdDate：2026/12/28
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : SingletonMonoBehaviour<PlayerController>
{
    // ====================
    //
    // メンバ変数
    //
    // ====================
    [Header("メインカメラの座標データ"), SerializeField] Transform camTr;

    [Header("移動関連の設定")]
    [SerializeField] float moveSpeed = 1.0f;
    [SerializeField] float rotSpeed = 10.0f;
    bool isWalk;

    [Header("重力"), SerializeField] float gravity = -9.81f;

    CharacterController _controller;
    Animator _animator;

    Vector2 moveInput;
    Vector3 velocity;

    // 現在のアイテム所持数 (参照用)
    public int CurrentItemCnt { get; private set; }

    // ====================
    //
    // メソッド
    //
    // ====================
    override protected void Awake() {
        // 継承元のAwakeメソッドを呼び出す
        base.Awake();

        // コンポーネント取得
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();

        // メインカメラが未設定の場合は自動取得
        if (camTr == null && Camera.main != null) camTr = Camera.main.transform;
    }

    // Update is called once per frame
    void Update() {
        MoveCharacter();        // キャラクターの移動関数
        ApplyGravity();            // 重力を適用
        if (GameManager.Instance != null && !GameManager.Instance.isGame)
            isWalk = false; // ゲーム中ではない場合は移動フラグを無効にする
        UpdateAnimation(isWalk);    // アニメーション更新メソッド
    }

    /// <summary>
    /// 移動処理を行うメソッド
    /// </summary>
    void MoveCharacter() {
        // カメラの位置座標がない場合は以降の処理を行わない
        if (camTr == null) return;

        // カメラの前方・右方向ベクトルを取得 → 水平面（Y軸）をフラットにする → ベクトルの正規化
        Vector3 camForword = camTr.forward;
        camForword.y = 0.0f;
        camForword.Normalize();
        Vector3 camRight = camTr.right;
        camRight.y = 0.0f;
        camRight.Normalize();

        // カメラ基準の移動方向ベクトルを算出
        Vector3 moveDir = (camForword * moveInput.y) + (camRight * moveInput.x);

        // 入力がある場合のみ、移動&回転処理を実行
        if (moveDir.sqrMagnitude > 0.001f) {
            // 移動フラグをオンにする
            isWalk = true;
            // 移動処理
            _controller.Move(moveDir * moveSpeed * Time.deltaTime);
            // キャラを移動方向へスムーズに向かせる
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotSpeed * Time.deltaTime);
        } else {
            // 移動入力がない場合は移動フラグをオフにする
            isWalk = false;
        }
    }

    /// <summary>
    /// アニメーションの更新処理を行うメソッド
    /// </summary>
    /// <param name="dir">方向</param>
    void UpdateAnimation(bool flg) {
        _animator.SetBool("isWalk", flg);
    }

    /// <summary>
    /// <b>重力適用メソッド</b><br/>
    /// 接地判定と重力計算を行う
    /// </summary>
    void ApplyGravity() {
        if (_controller.isGrounded && velocity.y < 0) {
            velocity.y = -2.0f;     // 傾斜などで浮かないよう小さな下向きの力を維持
        }
        velocity.y += gravity * Time.deltaTime;
        _controller.Move(velocity * Time.deltaTime);
    }

    // ======================================
    // 5. キャラを動かしてみよう
    //                                          移動入力を受け取る関数 記述部
    // ======================================
    // ↓↓↓ここから

    // ↑↑↑ここまで

#if false
    /// <summary>
    /// Input Systemから移動入力が送られてきた時に呼び出されるメソッド
    /// </summary>
    public void OnMove(InputAction.CallbackContext context) {
        // Move Actionの入力値を取得
        moveInput = context.ReadValue<Vector2>();
    }
#endif

    // ======================================
    //
    // 当たり判定を検知する関数 記述部
    //
    // ======================================
    public void OnTriggerEnter(Collider other)
    {
        // nullチェック
        if (ItemCounter.Instance == null || UIManager.Instance == null || SoundManager.Instance == null) return;

        // 衝突したオブジェクトのTag名が「Item」だった場合
        if (other.CompareTag("アイテムのタグ名"))
        {
            // アイテム取得 ===========================================
            /* ↓↓↓「6. アイテムを取れるようにしてみよう！」で追記 */

            /* ↑↑↑「6. アイテムを取れるようにしてみよう！」で追記 */
            // =====================================================

            // UI更新 ===============================================
            /* ↓↓↓「7. 最後の仕上げをしよう！」P.39で追記 */

            /* ↑↑↑「7. 最後の仕上げをしよう！」P.39で追記 */
            // ====================================================

            // アイテム取得時の効果音を再生する ===========================
            /* ↓↓↓「7. 最後の仕上げをしよう！」の「Mission 7-1 アイテムを取ったときの音を鳴らそう！」で追記 */

            /* ↑↑↑「7. 最後の仕上げをしよう！」の「Mission 7-1 アイテムを取ったときの音を鳴らそう！」で追記 */
            // ====================================================

            // アイテム削除 ==========================================
            /* ↓↓↓「6. アイテムを取れるようにしてみよう！」で追記 */

            /* ↑↑↑「6. アイテムを取れるようにしてみよう！」で追記 */
            // ====================================================
        }
    }

#if false
    /// <summary>
    /// 衝突検知用メソッド
    /// </summary>
    /// <param name="other">衝突したオブジェクトのコライダー</param>
    public void OnTriggerEnter(Collider other) {
        // nullチェック
        if (ItemCounter.Instance == null || UIManager.Instance == null || SoundManager.Instance == null) return;

        // 衝突したオブジェクトのTag名が「Item」だった場合
        if (other.CompareTag("Item")) {
            // アイテム取得
            CurrentItemCnt = ItemCounter.Instance.ItemCount(CurrentItemCnt);
            // UI更新
            UIManager.Instance.UpdateItemCountTxt(CurrentItemCnt);
            // アイテム取得時の効果音を再生
            SoundManager.Instance.PlaySE((int)SoundManager.SE_LIST.GET_SE);
            // アイテムを削除
            Destroy(other.gameObject);
        }
    }
#endif
}
