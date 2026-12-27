using UnityEngine;

/// <summary>
/// ゲーム管理クラス<br/>
/// UpdDate：2026/12/28
/// </summary>
public class GameManager : SingletonMonoBehaviour<GameManager> {
    // ====================
    //
    // メンバ定数
    //
    // ====================
    const int TARGET_ITEM_COUNT = 10;        // アイテムを集めなければいけない数(この部分は任意で調整)

    // ====================
    //
    // メンバ変数
    //
    // ====================
    public int TargetItemCnt { get { return TARGET_ITEM_COUNT; } } // 定数参照用

    public bool isGame { get; set; }                 // ゲーム中かどうかをチェックするフラグ
    public bool isGameClear { get; set; }       // ゲームクリアされたかどうかをチェックするフラグ

    [SerializeField] bool DEBUG_MODE = false;       // デバッグモード
    public bool isDebug { get; private set; }   // 参照用
    bool isCallDrawResultPanel = false;

    // ====================
    //
    // メソッド
    //
    // ====================
    override protected void Awake() {
        // 継承元のAwakeメソッドを呼び出す
        base.Awake();
        // デバッグモードを有効にする
        if (DEBUG_MODE) isDebug = true;
    }

    void Start() {
        GameInit();
    }

    void Update() {
        // アイテム所持数をチェック
        if (PlayerController.Instance.CurrentItemCnt == TARGET_ITEM_COUNT) {
            // ゲームフラグをオフにする
            isGame = false;

            // 一度だけリザルト画面を描画するメソッドを呼び出す
            if (!isCallDrawResultPanel) {
                isCallDrawResultPanel = !isCallDrawResultPanel;
                UIManager.Instance.DrawResultCanvas();
            }
        }
    }

    /// <summary>
    /// ゲームの初期化処理を行うメソッド
    /// </summary>
    void GameInit() {
        // ログ確認
        if (isDebug) Debug.Log("[DEBUG] ゲームの初期化処理を開始します。");
        if (UIManager.Instance != null) {
            // UI描画の初期化（タイトル画面を表示した状態にする）
            UIManager.Instance.Init();
            // フラグの初期化
            InitFlag();
        } else {
            isGame = true;
        }
        // ログ確認
        if (isDebug) Debug.Log("[DEBUG] ゲームの初期化処理が完了しました。");
    }

    /// <summary>
    /// フラグの初期化処理を行うメソッド
    /// </summary>
    void InitFlag() {
        isGame = false;
        isGameClear = false;
    }
}
