using UnityEngine;

/// <summary>
/// アイテムクラス<br/>
/// UpdDate：2026/12/28
/// </summary>
public class Item : MonoBehaviour {
    // ====================
    //
    // メンバ変数
    //
    // ====================
    [Header("回転角度(°/s)"), SerializeField] float rotSpd = 90.0f;
    [Header("上下運動の振幅"), SerializeField] float amplitude = 0.25f;
    [Header("上下運動の周期速度"), SerializeField] float frequency = 2.0f;
    Vector3 startPos;

    // ====================
    //
    // メソッド
    //
    // ====================
    void Start() {
        // アイテムの位置座標を取得
        startPos = transform.position;
    }

    void Update() {
        // Y軸を中心に回転（ワールド座標）
        transform.Rotate(Vector3.up, rotSpd * Time.deltaTime, Space.World);
        // sinを使った上下浮遊
        float newY = startPos.y + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }
}
