using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraController : MonoBehaviour
{
    private GameObject arrow; // プレイヤー情報格納用
    private Vector3 offset;   // 相対距離取得用

    void Start()
    {
        // Arrowの情報を取得
        this.arrow = GameObject.Find("Arrow");

        // メインカメラ（自分自身）とArrowとの相対距離を求める
        offset = transform.position - arrow.transform.position;
    }

    void Update()
    {
        // 新しいトランスフォームの値を代入する
        transform.position = arrow.transform.position + offset;
    }
}
