using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ユーザーインターフェース(UI)管理クラス
/// </summary>
public class UIManager : SingletonMonoBehaviour<UIManager>
{
    // ====================
    // Canvasリスト(列挙型)
    // ====================
    enum CANVAS_LIST
    {
        TITLE, GAME, RESULT
    }

    // ====================
    // メンバ変数宣言部
    // ====================
    [Header("UI画面"), SerializeField] GameObject[] uiObjs;       // UI画面

    [SerializeField] Text diamondCount_textUI;       // ダイアモンド取得数カウントUI


    /// <summary>
    /// 初期化を行うメソッド
    /// </summary>
    public void Init()
    {
        if (GameManager.Instance.isDebug)
        {
            // ログ確認用
            Debug.Log("[DEBUG] ゲームの初期化処理を開始します。");
        }

        // ゲームクリアフラグを初期化
        GameManager.Instance.isGameClear = false;

        // 全てのCanvasを非表示にする
        for (int i = 0; i < uiObjs.Length; i++)
        {
            uiObjs[i].SetActive(false);
        }

        // 画面をタイトル画面の状態にする
        uiObjs[(int)CANVAS_LIST.TITLE].SetActive(true);

        if (GameManager.Instance.isDebug)
        {
            // ログ確認用
            Debug.Log("[DEBUG] ゲームの初期化処理が完了しました。");
        }
    }

    /// <summary>
    /// リザルト画面を表示するメソッド
    /// </summary>
    public void DrawResultCanvas()
    {
        uiObjs[(int)CANVAS_LIST.GAME].SetActive(false);
        uiObjs[(int)CANVAS_LIST.RESULT].SetActive(true);

        if (GameManager.Instance.isDebug)
        {
            // ログ確認用
            Debug.Log("[DEBUG] リザルト画面が表示されました。");
        }
    }

    /// <summary>
    /// ダイヤ取得数UIの更新処理を行うメソッド
    /// </summary>
    /// <param name="cnt">ダイヤ取得数</param>
    public void UpdateDiaCountText(int cnt)
    {
        diamondCount_textUI.text = $"{cnt} / 10";

        if (GameManager.Instance.isDebug)
        {
            // ログ確認用
            Debug.Log("[DEBUG] ダイヤ取得数テキストUIが更新されました。");
        }
    }

    #region UIボタン押下時のメソッド
    /// <summary>
    /// 「ゲームスタート」ボタン押下時に呼び出されるメソッド
    /// </summary>
    public void OnPushGameStart()
    {
        // =================================
        // 7. 最後の仕上げをしよう！
        //          ボタン押下時の効果音再生呼び出し処理 記述部
        // =================================
        // ↓↓↓ここから

        // ↑↑↑ここまで

#if false
        // 押下時のSEを再生する
        SoundManager.Instance.PlaySE((int)SoundManager.SE_LIST.CONFILM_SE);
#endif

        // タイトル画面を非表示にして、ゲーム画面にする
        uiObjs[(int)CANVAS_LIST.TITLE].SetActive(false);
        uiObjs[(int)CANVAS_LIST.GAME].SetActive(true);

        // ゲーム開始フラグをオンにする
        GameManager.Instance.isGame = true;
        if (GameManager.Instance.isDebug)
        {
            // ログ確認用
            Debug.Log("[DEBUG] ゲームが開始されました");
        }
    }

    /// <summary>
    /// 「タイトルへ」ボタン押下時に呼び出されるメソッド
    /// </summary>
    public void OnPushTitleBack()
    {
        // =================================
        // 7. 最後の仕上げをしよう！
        //          ボタン押下時の効果音再生呼び出し処理 記述部
        // =================================
        // ↓↓↓ここから

        // ↑↑↑ここまで

#if false
        // 押下時のSEを再生する
        SoundManager.Instance.PlaySE((int)SoundManager.SE_LIST.CONFILM_SE);
# endif
        // ゲームクリア画面を非表示にして、タイトル画面にする
        Init();
    }
#endregion
}