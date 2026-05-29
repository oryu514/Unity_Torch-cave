using UnityEngine;
using UnityEngine.InputSystem;

public class DarkMaskController : MonoBehaviour
{
    public Material darkMaterial;

    [Range(0.01f, 1f)]
    public float size = 0.15f;

    [Range(0.001f, 1f)]
    public float softness = 0.2f;

    void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector2 uv = new Vector2(
            mousePos.x / Screen.width,
            mousePos.y / Screen.height
        );

        darkMaterial.SetVector(
            "_Position",
            new Vector4(uv.x, uv.y, 0, 0)
        );

        darkMaterial.SetFloat("_Size", size);

        darkMaterial.SetFloat("_Softness", softness);
    }
}