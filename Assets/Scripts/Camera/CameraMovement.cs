using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [Header("Camara Movimiento")]
    [SerializeField] private float sensibilidad = 100f;
    [SerializeField] private float rotacionVertical = 0f;
    [SerializeField] private float rotacionHorizontal = 0f;
    [SerializeField] private Transform player;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        CamaraMove();
    }

    void CamaraMove()
    {
        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        float valorX = delta.x * Time.deltaTime * sensibilidad;
        float valorY = delta.y * Time.deltaTime * sensibilidad;

        rotacionHorizontal += valorX;
        rotacionVertical -= valorY;

        rotacionVertical = math.clamp(rotacionVertical, -85f, 85f);

        transform.localRotation = Quaternion.Euler(rotacionVertical, 0f, 0f);
        player.Rotate(Vector3.up * valorX);
    }
}
