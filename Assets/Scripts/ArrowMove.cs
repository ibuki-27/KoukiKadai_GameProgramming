using UnityEngine;
using UnityEngine.InputSystem;

public class ArrowMove : MonoBehaviour
{
    private ArrowInputActions _actions;

    public float moveSpeed = 5f;

    private void Awake()
    {
        // 生成されたクラスのインスタンスを作成
        _actions = new ArrowInputActions();
    }

    private void OnEnable()
    {
        // 入力の有効化
        _actions.Enable();
    }

    private void OnDisable()
    {
        // 入力の無効化
        _actions.Disable();
    }

    private void OnDestroy()
    {
        // メモリリーク防止のため破棄
        _actions.Dispose();
    }

    void Update()
    {
        // 入力の取得
        float _moveInput = _actions.Arrow.Move.ReadValue<float>();

        // 方向ベクトルを作成
        Vector3 direction = new Vector3(0, 0, _moveInput);

        // 正規化
        direction.Normalize();

        // 移動量を計算
        Vector3 movement = direction * moveSpeed * Time.deltaTime;

        // 位置を更新
        transform.position += movement;

    }
}
