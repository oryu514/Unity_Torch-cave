using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLightFollow : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    [SerializeField] private float distanceFromCamera = 10f;

    void Update()
    {
        // 新InputSystemのマウス座標取得
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector3 screenPos = new Vector3(
            mousePos.x,
            mousePos.y,
            distanceFromCamera
        );

        // スクリーン座標 → ワールド座標
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPos);

        transform.position = worldPos;
    }
}