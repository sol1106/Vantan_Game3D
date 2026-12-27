using UnityEngine;

/// <summary>
/// サウンド管理クラス<br/>
/// UpdDate：2026/12/28
/// </summary>
public class SoundManager : SingletonMonoBehaviour<SoundManager> {
    // ============================================
    //
    // サウンドリスト(BGM・SE)
    // ・ゲーム内で使用したいBGMやSEがあれば、この列挙に追記
    //
    // ============================================
    public enum BGM_LIST {
        GAME_BGM,
        /* ここに追記 */
        MAX
    }
    public enum SE_LIST {
        CONFILM_SE,
        GET_SE,
        /* ここに追記 */
        MAX
    }

    // ====================
    //
    // メンバ変数
    //
    // ====================
    [Header("音源配列"), SerializeField] AudioSource[] bgm;
    [Header("効果音配列"), SerializeField] AudioSource[] se;


    // ====================
    //
    // メソッド
    //
    // ====================
    /// <summary>
    /// Startメソッドが呼ばれるよりも前の段階で一度だけ呼ばれるメソッド
    /// </summary>
    override protected void Awake() {
        base.Awake();
        // シーン間で共有して使用する(シーン遷移しても削除せず指定したオブジェクトを読み込む)
        DontDestroyOnLoad(this.gameObject);
    }

    /// <summary>
    /// 効果音を再生するメソッド
    /// </summary>
    /// <param name="soundToPlay">se配列のインデックス番号</param>
    public void PlaySE(int soundToPlay) {
        if (soundToPlay < se.Length) se[soundToPlay].Play();
    }

    /// <summary>
    /// 音源を再生するメソッド
    /// </summary>
    /// <param name="musicToPlay">bgm配列のインデックス番号</param>
    public void PlayBGM(int musicToPlay) {
        // 音源が流れている場合は再生を停止する
        if (!bgm[musicToPlay].isPlaying) StopMusic();
        // 引数で受け取ったインデックス番号が、登録されているbgm配列内に存在する場合
        if (musicToPlay < bgm.Length) bgm[musicToPlay].Play();
    }

    /// <summary>
    /// 音源の再生を中止するメソッド
    /// </summary>
    public void PauseMusic() {
        for (int i = 0; i < bgm.Length; i++) bgm[i].Pause();
    }

    /// <summary>
    /// 音源の再生を再開するメソッド
    /// </summary>
    public void UnPauseMusic() {
        for (int i = 0; i < bgm.Length; i++) bgm[i].UnPause();
    }

    /// <summary>
    /// 音源の再生を停止するメソッド
    /// </summary>
    public void StopMusic() {
        for (int i = 0; i < bgm.Length; i++) bgm[i].Stop();
    }
}