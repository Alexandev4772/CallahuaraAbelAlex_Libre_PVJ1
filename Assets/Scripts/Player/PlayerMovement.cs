using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Datos del jugador")]
    [SerializeField] private PlayerStats stats;
    [SerializeField] private ActualStats actualStats;

    [Header("Gravedad y Suelo")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] public float rayDistance = 1.3f;
    [SerializeField] public LayerMask groundLayer;
    [SerializeField] private bool isGrounded;

    [Header("Animación")]
    [SerializeField] private Animator animator;

    private float horizontalMove;
    private float verticalMove;

    private CharacterController controller;
    private PlayerAttack playerAttack;
    private Vector3 movimiento;
    private Vector3 movimientoGravitatorio;

    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerAttack = GetComponent<PlayerAttack>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (stats != null)
        {
            HealthSystem.instance?.RegisterPlayer(gameObject, stats, actualStats);
        }
    }

    void Update()
    {
        if (HealthSystem.instance != null && HealthSystem.instance.IsDead(gameObject))
            return;

        if (GameManager.instance != null && GameManager.instance.CurrentState != GameState.Playing)
            return;

        CheckGround();
        Move();
        Jump();
        Gravedad();
    }

    public void RegisterAttack(PlayerAttack attack)
    {
        playerAttack = attack;
        if (playerAttack != null && stats != null)
            playerAttack.SetStats(stats);
    }

    void Move()
    {
        if (stats == null) return;

        horizontalMove = Input.GetAxis("Horizontal");
        verticalMove = Input.GetAxis("Vertical");

        movimiento = (transform.right * horizontalMove + transform.forward * verticalMove).normalized;
        if (controller != null && controller.enabled)
        {
            controller.Move(movimiento * stats.velocidad * Time.deltaTime);
        }

        if (animator != null)
        {
            bool isRunning = movimiento.sqrMagnitude > 0.01f;
            animator.SetBool(IsRunningHash, isRunning);
        }
    }

    void CheckGround()
    {
        Vector3 origin = transform.position;
        isGrounded = Physics.Raycast(origin, Vector3.down, rayDistance, groundLayer);
        Debug.DrawRay(origin, Vector3.down * rayDistance, Color.red);
    }

    void Jump()
    {
        if (stats == null) return;

        if (Keyboard.current != null && isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            movimientoGravitatorio.y = stats.jumpForce;
        }
    }

    void Gravedad()
    {
        if (controller == null || !controller.enabled) return;

        if (controller.isGrounded && movimientoGravitatorio.y < 0)
        {
            movimientoGravitatorio.y = -1f;
        }

        movimientoGravitatorio.y += gravity * Time.deltaTime;
        controller.Move(movimientoGravitatorio * Time.deltaTime);
    }

    public void SetStats(PlayerStats newStats)
    {
        stats = newStats;
        if (playerAttack != null)
            playerAttack.SetStats(newStats);
    }


    private void OnDrawGizmos()
    {
        Vector3 origin = transform.position;

        // Raycast de suelo (mismo origen, dirección y distancia que CheckGround)
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(origin, origin + Vector3.down * rayDistance);
        Gizmos.DrawWireSphere(origin + Vector3.down * rayDistance, 0.08f);

        // Origen del raycast
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, 0.1f);

        // Dirección de movimiento (forward / right)
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(origin + Vector3.up * 0.1f, transform.forward * 1.5f);
        Gizmos.color = Color.magenta;
        Gizmos.DrawRay(origin + Vector3.up * 0.1f, transform.right * 1.5f);
    }
}
