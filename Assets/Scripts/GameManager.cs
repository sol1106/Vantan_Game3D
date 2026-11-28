using UnityEngine;

/// <summary>
/// ゲーム管理クラス
/// </summary>
public class GameManager : SingletonMonoBehaviour<GameManager>
{
    const int TARGET_DIAMOND_COUNT = 10;        // ダイヤモンドを集めなければいけない数(この部分は任意で調整)
    public bool isGame { get; set; }       // ゲームフラグ
    public bool isGameClear { get; set; }       // ゲームクリアフラグ

    [SerializeField] bool DEBUG_MODE = false;       // デバッグモード
    public bool isDebug { get; private set; }   // 参照用


    bool isCallDrawResultPanel = false;

    override protected void Awake()
    {
        base.Awake();

        // デバッグモードを有効にする
        if (DEBUG_MODE)
        {
            isDebug = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ゲームの初期化処理を行う
        GameInit();
    }

    // Update is called once per frame
    void Update()
    {
        // ダイヤ所持数をチェックし、全て集めれていたらクリアフラグをオンにする
        if (PlayerController.Instance.CurrentDiaCnt == TARGET_DIAMOND_COUNT)
        {
            // ゲームフラグをオフにする
            isGame = false;

            // 一度だけリザルト画面を描画するメソッドを呼び出す
            if (!isCallDrawResultPanel)
            {
                isCallDrawResultPanel = !isCallDrawResultPanel;
                UIManager.Instance.DrawResultCanvas();
            }
        }
    }

    /// <summary>
    /// ゲームの初期化処理を行うメソッド
    /// </summary>
    void GameInit()
    {
        if (UIManager.Instance != null)
        {
            // UI描画の初期化（タイトル画面を表示した状態にする）
            UIManager.Instance.Init();

            // フラグをオフにする
            isGame = false;
            isGameClear = false;
        }
        else
        {
            isGame = true;
        }
    }
}
