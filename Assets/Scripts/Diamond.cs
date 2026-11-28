using UnityEngine;

/// <summary>
/// ダイアモンドクラス
/// </summary>
public class Diamond : MonoBehaviour
{
    [Header("1秒間に回転する角度"), SerializeField] float rotSpd = 90.0f;
    [Header("上下運動の振り幅"), SerializeField] float amplitude = 0.25f;
    [Header("上下運動の周期速度"), SerializeField] float frequency = 2.0f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // Y軸を中心に回転（ワールド座標）
        transform.Rotate(Vector3.up, rotSpd * Time.deltaTime, Space.World);

        // sinを使った上下浮遊
        float newY = startPos.y + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }
}
