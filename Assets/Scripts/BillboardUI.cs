using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Transform mainCamera;

    void Start()
    {
        mainCamera = Camera.main.transform;
    }

    void LateUpdate()
    {
        // カメラの方を向かせつつ、上下反転しないようにforwardベクトルの向きを修正
        transform.forward = mainCamera.forward;
    }
}