using System;
using UnityEngine;

public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
    static T instance;      // インスタンス変数
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                Type t = typeof(T);

                instance = (T)FindAnyObjectByType(t);
                if (instance == null)
                {
                    Debug.LogError(t + " をアタッチしているGameObjectが見当たりません");
                }
            }

            return instance;
        }
    }

    virtual protected void Awake()
    {
        // 他のGameObjectにアタッチされているか調べる
        // アタッチされていない場合は破棄する
        if (this != Instance)
        {
            Destroy(this.gameObject);
            Debug.LogError(
                typeof(T) + 
                    " は既に他のGameObjectにアタッチされているため、コンポーネントを破棄しました。" +
                    " アタッチされているGameObjectは " + Instance.gameObject.name + " です。");
            return;
        }
    }
}