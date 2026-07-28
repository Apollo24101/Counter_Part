using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float acceleration = 8f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float airControl = 0.5f;

    [Header("Gravity")]
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.25f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;

    private Vector2 moveInput;
    private Vector3 currentVelocity;

    private bool jumpRequested;
    private bool isGrounded;

    // ===========================
    // Called by PlayerInputRouter
    // ===========================

    public void SetMoveInput(Vector2 input)
    {
        moveInput = input;
    }

    public void Jump()
    {
        jumpRequested = true;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundLayer);
    }

    private void FixedUpdate()
    {
        Vector3 inputDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        float control = isGrounded ? 1f : airControl;

        Vector3 targetVelocity =
            transform.forward * inputDirection.z * moveSpeed +
            transform.right * inputDirection.x * moveSpeed;

        currentVelocity = Vector3.Lerp(
            currentVelocity,
            targetVelocity,
            acceleration * control * Time.fixedDeltaTime);

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector3(
            currentVelocity.x,
            rb.linearVelocity.y,
            currentVelocity.z);

        if (jumpRequested && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequested = false;
        }

        if (rb.linearVelocity.y < 0)
            rb.linearVelocity += Vector3.up * Physics.gravity.y *
                                 (fallMultiplier - 1) * Time.fixedDeltaTime;

        if (rb.linearVelocity.y > 0 && !jumpRequested)
            rb.linearVelocity += Vector3.up * Physics.gravity.y *
                                 (lowJumpMultiplier - 1) * Time.fixedDeltaTime;

#else
        rb.velocity = new Vector3(
            currentVelocity.x,
            rb.velocity.y,
            currentVelocity.z);

        if (jumpRequested && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequested = false;
        }

        if (rb.velocity.y < 0)
            rb.velocity += Vector3.up * Physics.gravity.y *
                           (fallMultiplier - 1) * Time.fixedDeltaTime;

        if (rb.velocity.y > 0 && !jumpRequested)
            rb.velocity += Vector3.up * Physics.gravity.y *
                           (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
#endif
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}