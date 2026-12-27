using UnityEngine;

/// <summary>
/// アイテム取得数カウント用クラス<br/>
/// UpdDate：2026/12/26
/// </summary>
public class ItemCounter : SingletonMonoBehaviour<ItemCounter> {
    /// <summary>
    /// <b>アイテムの所持数をカウントアップするメソッド</b><br/>
    /// 引数で渡された現在のアイテム所持数に1加算した値を返す
    /// </summary>
    /// <param name="_cnt">現在のアイテム所持数</param>
    /// <returns>加算後のアイテム所持数</returns>
    public int ItemCount(int _cnt) { return ++_cnt; }
}
