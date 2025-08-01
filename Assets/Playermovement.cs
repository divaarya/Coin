using UnityEngine;
using UnityEngine.InputSystem;

public class Playermovement : MonoBehaviour
{
    // Variabel yang bisa di-tweak dari Inspector
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] public float jumpForce = 8f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    // Variabel internal
    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isGrounded;
    InputAction moveAction;
    InputAction jumpAction;

    void Awake()
    {
        // Setup Input System
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    void Start()
    {
        // Ambil komponen Rigidbody untuk digunakan nanti
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        jumpAction.performed += OnJump;
    }

    void OnDisable()
    {
        jumpAction.performed -= OnJump;
    }

    void Update()
    {
        // 1. Cek apakah menyentuh tanah
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundLayer);

        // 2. Baca input gerakan
        Vector2 movement = moveAction.ReadValue<Vector2>();
        moveInput = new Vector3(movement.x, 0f, movement.y);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            // Beri gaya ke atas secara instan
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Terapkan kecepatan ke Rigidbody
        Vector3 targetVelocity = moveInput.normalized * moveSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
    }
}
