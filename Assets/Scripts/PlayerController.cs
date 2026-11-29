using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤー制御クラス
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : SingletonMonoBehaviour<PlayerController>
{
    // ====================
    // メンバ変数宣言部
    // ====================
    [Header("メインカメラの座標データ")]
    [SerializeField] Transform camTr;

    [Header("移動関連の設定")]
    [SerializeField] float moveSpeed = 1.0f;
    [SerializeField] float rotSpeed = 10.0f;
    bool isWalk;

    [Header("重力"), SerializeField] float gravity = -9.81f;

    CharacterController _controller;
    Animator _animator;

    Vector2 moveInput;
    Vector3 velocity;

    // 現在のダイヤ所持数
    public int CurrentDiaCnt { get; private set; }


    override protected void Awake()
    {
        base.Awake();

        // コンポーネント取得
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();

        // メインカメラが未設定の場合は自動取得
        if (camTr == null && Camera.main != null)
        {
            camTr = Camera.main.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        MoveCharacter();
        ApplyGravity();

        if (GameManager.Instance != null && !GameManager.Instance.isGame)
        {
            isWalk = false;
        }
        UpdateAnimation(isWalk);
    }

    /// <summary>
    /// 移動処理を行うメソッド
    /// </summary>
    void MoveCharacter()
    {
        if (camTr == null) return;

        // カメラの前方・右方向ベクトルを取得し、水平面（Y軸）をフラットにする
        Vector3 camForword = camTr.forward;
        Vector3 camRight = camTr.right;

        camForword.y = 0.0f;
        camRight.y = 0.0f;

        // ベクトルの正規化
        camForword.Normalize();
        camRight.Normalize();

        // カメラ基準の移動方向ベクトルを算出
        Vector3 moveDir = (camForword * moveInput.y) + (camRight * moveInput.x);

        // 入力がある場合のみ、移動&回転処理を実行
        if (moveDir.sqrMagnitude > 0.001f)
        {
            // 移動フラグをオンにする
            isWalk = true;

            // 移動処理
            _controller.Move(moveDir * moveSpeed * Time.deltaTime);

            // キャラを移動方向へスムーズに向かせる
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotSpeed * Time.deltaTime);
        }
        else
        {
            // 移動入力がない場合は移動フラグをオフにする
            isWalk = false;
        }
    }


    /// <summary>
    /// アニメーションの更新処理を行うメソッド
    /// </summary>
    /// <param name="dir">方向</param>
    void UpdateAnimation(bool flg)
    {
        _animator.SetBool("isWalk", flg);
    }

    /// <summary>
    /// 重力適用メソッド
    /// </summary>
    void ApplyGravity()
    {
        // 接地判定と重力計算
        if (_controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2.0f;     // 傾斜などで浮かないように小さな下向きの力を維持させる
        }

        velocity.y += gravity * Time.deltaTime;
        _controller.Move(velocity * Time.deltaTime);
    }

    /// <summary>
    /// Input Systemから移動入力が送られてきた時に呼び出されるメソッド
    /// </summary>
    /// <param name="context"></param>
    public void OnMove(InputAction.CallbackContext context)
    {
        // Move Actionの入力値を取得
        moveInput = context.ReadValue<Vector2>();
    }

#if false
    /// <summary>
    /// 衝突検知用メソッド
    /// </summary>
    /// <param name="other"></param>
    public void OnTriggerEnter(Collider other)
    {
        // 衝突したオブジェクトのTag名が「Diamond」だった場合
        if (other.CompareTag("Diamond"))
        {
            // ダイヤ取得
            if (DiamondCounter.Instance != null)
            {
                CurrentDiaCnt = DiamondCounter.Instance.DiamondCount(CurrentDiaCnt);
            }

            if (GameManager.Instance != null && GameManager.Instance.isDebug)
            {
                // ログ確認用
                Debug.Log("[DEBUG] ダイヤGET!!");
            }

            // UI更新
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateDiaCountText(CurrentDiaCnt);
            }

            // ダイヤ取得時の効果音を再生する
            SoundManager.Instance.PlaySE((int)SoundManager.SE_LIST.GET_SE);

            // ダイヤを削除
            Destroy(other.gameObject);
        }
    }
#endif


    /// <summary>
    /// 衝突検知用メソッド
    /// </summary>
    /// <param name="other"></param>
    public void OnTriggerEnter(Collider other)
    {
        // 衝突したオブジェクトのTag名が「Diamond」だった場合
        if (other.CompareTag("Diamond"))
        {
            // ログ確認
            Debug.Log(other.gameObject.name + " / tag:" + other.tag);

            // ダイヤ取得
            if (DiamondCounter.Instance != null)
            {
                CurrentDiaCnt = DiamondCounter.Instance.DiamondCount(CurrentDiaCnt);
            }

            // UI更新
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateDiaCountText(CurrentDiaCnt);
            }

            // ダイヤ取得時の効果音を再生する
            SoundManager.Instance.PlaySE((int)SoundManager.SE_LIST.GET_SE);

            // ダイヤを削除
            Destroy(other.gameObject);
        }
    }

}
