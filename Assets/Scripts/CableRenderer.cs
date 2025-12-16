using UnityEngine;

// Line Rendererコンポーネントがアタッチされていることを保証する
[RequireComponent(typeof(LineRenderer))]
public class CableRenderer : MonoBehaviour
{
    // インスペクターから台車と荷物を設定するための変数
    public Transform trolley; // 台車のTransform
    public Transform load;    // 荷物のTransform

    private LineRenderer lineRenderer;

    void Awake()
    {
        // 自分にアタッチされているLine Rendererを取得
        lineRenderer = GetComponent<LineRenderer>();
    }

    // 毎フレーム呼ばれる
    void Update()
    {
        // 線の始点(0番目)を台車の位置に設定
        lineRenderer.SetPosition(0, trolley.position);

        // 線の終点(1番目)を荷物の位置に設定
        lineRenderer.SetPosition(1, load.position);
    }
}
