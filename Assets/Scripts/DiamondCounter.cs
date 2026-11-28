using UnityEngine;
/// <summary>
/// ダイアモンド取得数カウント用クラス
/// </summary>
public class DiamondCounter : SingletonMonoBehaviour<DiamondCounter>
{
    /// <summary>
    /// ダイアモンドの取得数をカウントアップするメソッド
    /// </summary>
    /// <param name="_cnt"></param>
    /// <returns></returns>
    public int DiamondCount(int _cnt)
    {
        _cnt++;        // 現在のダイヤ所持数 + 1を返す
        if (GameManager.Instance.isDebug)
        {
            // ログ確認
            Debug.Log($"[DEBUG] 現在のダイヤ所持数：{_cnt}");
        }
        return _cnt;
    }
}