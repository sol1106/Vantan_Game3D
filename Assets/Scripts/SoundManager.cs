using UnityEngine;

/// <summary>
/// サウンド管理クラス
/// </summary>
public class SoundManager : SingletonMonoBehaviour<SoundManager>
{
    // ====================
    // サウンドリスト(BGM・SE)
    // ====================
    public enum BGM_LIST
    {
        GAME_BGM, MAX
    }
    public enum SE_LIST
    {
        CONFILM_SE, GET_SE, MAX
    }

    // ====================
    // メンバ変数宣言部
    // ====================
    [SerializeField] AudioSource[] bgm;     // 音源
    [SerializeField] AudioSource[] se;         // 効果音

    override protected void Awake()
    {
        base.Awake();

        // シーン間で共有して使用する
        DontDestroyOnLoad(this.gameObject);
    }

    /// <summary>
    /// 効果音を再生するメソッド
    /// </summary>
    /// <param name="soundToPlay">se配列のインデックス番号</param>
    public void PlaySE(int soundToPlay)
    {
        if (soundToPlay < se.Length)
        {
            se[soundToPlay].Play();
        }
    }

    /// <summary>
    /// 音源を再生するメソッド
    /// </summary>
    /// <param name="musicToPlay">bgm配列のインデックス番号</param>
    public void PlayBGM(int musicToPlay)
    {
        // 音源が流れている場合は再生を停止する
        if (!bgm[musicToPlay].isPlaying)
        {
            StopMusic();
        }

        // 引数で受け取ったインデックス番号が、登録されているbgm配列内に存在する場合
        if (musicToPlay < bgm.Length)
        {
            // 音源を再生する
            bgm[musicToPlay].Play();
        }
    }

    /// <summary>
    /// 音源の再生を中止するメソッド
    /// </summary>
    public void PauseMusic()
    {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i].Pause();
        }
    }

    /// <summary>
    /// 音源の再生を再開するメソッド
    /// </summary>
    public void UnPauseMusic()
    {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i].UnPause();
        }
    }

    /// <summary>
    /// 音源の再生を停止するメソッド
    /// </summary>
    public void StopMusic()
    {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i].Stop();
        }
    }
}