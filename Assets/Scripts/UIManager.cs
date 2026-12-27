using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ユーザーインターフェース(UI)管理クラス<br/>
/// UpdDate：2026/12/26
/// </summary>
public class UIManager : SingletonMonoBehaviour<UIManager> {
    // ======================================
    //
    // Canvasリスト(列挙型)
    // ・ゲーム内で使用したい画面UIがあればここに追記
    //
    // ======================================
    enum CANVAS_LIST {
        TITLE,
        GAME,
        RESULT,
        /* ここに追記 */
        MAX
    }

    // ====================
    //
    // メンバ変数
    //
    // ====================
    [Header("UI画面"), SerializeField] GameObject[] uiObjs;
    [Header("アイテム取得数カウントUI"), SerializeField] Text ItemCount_textUI;


    // ====================
    //
    // メソッド
    //
    // ====================
    /// <summary>
    /// 初期化処理メソッド
    /// </summary>
    public void Init() {
        // タイトル画面表示
        DrawCanvas(CANVAS_LIST.TITLE);
    }

    /// <summary>
    /// UI画面の状態を初期化し任意の画面を表示するメソッド
    /// </summary>
    void DrawCanvas(CANVAS_LIST canvas) {
        // 全てのCanvasを非表示にする
        for (int i = 0; i < uiObjs.Length; i++) uiObjs[i].SetActive(false);
        // 任意の画面UIを表示する
        uiObjs[(int)canvas].SetActive(true);
    }

    /// <summary>
    /// リザルト画面を表示するメソッド
    /// </summary>
    public void DrawResultCanvas() {
        // リザルト画面表示
        DrawCanvas(CANVAS_LIST.RESULT);
        // ログ確認
        if (GameManager.Instance.isDebug) Debug.Log("[DEBUG] リザルト画面が表示されました。");
    }

    /// <summary>
    /// アイテム取得数UIの更新処理を行うメソッド
    /// </summary>
    /// <param name="cnt">アイテム取得数</param>
    public void UpdateItemCountTxt(int cnt) {
        // 「現在のアイテム所持数 / 目標数」
        ItemCount_textUI.text = $"{cnt} / {GameManager.Instance.TargetItemCnt}";
        // ログ確認
        if (GameManager.Instance.isDebug) Debug.Log("[DEBUG] ダイヤ取得数テキストUIが更新されました。");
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
        // ゲーム画面を表示
        DrawCanvas(CANVAS_LIST.GAME);
        // ゲーム開始フラグをオンにする
        GameManager.Instance.isGame = true;
        // ログ確認
        if (GameManager.Instance.isDebug) Debug.Log("[DEBUG] ゲームが開始されました");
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