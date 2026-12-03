using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Datos del jugador")]
    [SerializeField] private PlayerStats stats;

    [Header("Gravedad y Suelo")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] public float rayDistance = 1.3f;
    [SerializeField] public LayerMask groundLayer;
    [SerializeField] private bool isGrounded;

    private float horizontalMove;
    private float verticalMove;
    private float currentSpeed;
    private float currentJumpForce;

    private CharacterController controller;
    private Vector3 movimiento;
    private Vector3 movimientoGravitatorio;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (stats != null)
        {
            currentSpeed = stats.velocidad;
            currentJumpForce = stats.jumpForce;
        }
        else
        {
            Debug.LogWarning("PlayerStats no asignado en " + name + ". Usando valores por defecto.");
            currentSpeed = 4f;
            currentJumpForce = 8f;
        }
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
        controller.Move(movimiento * currentSpeed * Time.deltaTime);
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
            movimientoGravitatorio.y = currentJumpForce;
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

    public void SetStats(PlayerStats newStats)
    {
        stats = newStats;
        if (stats != null)
        {
            currentSpeed = stats.velocidad;
            currentJumpForce = stats.jumpForce;
        }
    }
}
