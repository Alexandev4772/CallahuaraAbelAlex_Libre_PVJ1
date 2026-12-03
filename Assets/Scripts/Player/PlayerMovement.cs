using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private float horizontalMove;
    private float verticalMove;

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 4f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -20f;

    [Header("Chequeo de Suelo (Raycast)")]
    [SerializeField] public float rayDistance = 1.3f;
    [SerializeField] public LayerMask groundLayer;
    [SerializeField] private bool isGrounded;

    private CharacterController controller;
    private Vector3 movimiento;
    private Vector3 movimientoGravitatorio;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        CheckGround();
        Move();
        Jump();
        Gravedad();
    }

    void Move()
    {
        horizontalMove = 0f;
        verticalMove = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontalMove -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontalMove += 1f;

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                verticalMove -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                verticalMove += 1f;
        }

        movimiento = (transform.right * horizontalMove + transform.forward * verticalMove).normalized;
        controller.Move(movimiento * velocidad * Time.deltaTime);
    }

    void CheckGround()
    {
        Vector3 origin = transform.position;
        isGrounded = Physics.Raycast(origin, Vector3.down, rayDistance, groundLayer);
        Debug.DrawRay(origin, Vector3.down * rayDistance, Color.red);
    }

    void Jump()
    {
        if (Keyboard.current != null && isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            movimientoGravitatorio.y = jumpForce;
        }
    }

    void Gravedad()
    {
        if (controller.isGrounded && movimientoGravitatorio.y < 0)
        {
            movimientoGravitatorio.y = -2f;
        }

        movimientoGravitatorio.y += gravity * Time.deltaTime;
        controller.Move(movimientoGravitatorio * Time.deltaTime);
    }
}
