using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // プレイヤー
    public Vector3 offset = new Vector3(0, 3, -10);

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}