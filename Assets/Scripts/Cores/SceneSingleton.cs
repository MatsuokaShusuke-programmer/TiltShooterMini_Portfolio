using UnityEngine;

/* * シーン内でのみ有効なシングルトンクラス
 * <T>は、このクラスを継承する具体的な型
 * MonoBehaviourを継承しているため、Unityのコンポーネントとして利用可能
 * where T : Singleton<T>は、TがSingleton<T>を継承することを強制する型制約
 */
public class SceneSingleton<T> : MonoBehaviour where T : SceneSingleton<T>
{
    // このシーン内の唯一のインスタンスを保持する静的フィールド
    private static T _ins;
    
    /* * インスタンスにアクセスするためのプロパティ
     * 外部からはこのプロパティを通じてのみインスタンスにアクセス可能
     */
    public static T ins
    {
        get { return _ins; }
    }
    
    // 派生クラスで初期化処理をオーバーライド可能
    protected virtual void Awake()
    {
        // 既にインスタンスが存在する場合、重複するゲームオブジェクトを破棄
        if (_ins != null && _ins != this)
        {
            Destroy(gameObject);
            return;
        }

        // 現在のインスタンスを唯一のインスタンスとして設定
        _ins = (T)this;
    }
}