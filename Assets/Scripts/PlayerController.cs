using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 5f;
    public float jumpForce = 10f;
    
    [Header("Glide Settings")]
    public float standardGravity = 3f;
    public float glideGravity = 0.5f;
    public float maxFallSpeed = -2f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;

    private Rigidbody2D rb;
    public bool isGrounded { get; private set; }
    public bool isGliding { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = standardGravity;
    }

    void Update()
    {
        // Move the rooster forward constantly
        transform.Translate(Vector2.right * forwardSpeed * Time.deltaTime);

        CheckGrounded();
        HandleInput();
    }

    void HandleInput()
    {
        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Glide (Hold Jump while falling)
        if (Input.GetButton("Jump") && rb.linearVelocity.y < 0 && !isGrounded)
        {
            isGliding = true;
            rb.gravityScale = glideGravity;
            
            // Cap the fall speed while gliding
            if (rb.linearVelocity.y < maxFallSpeed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
            }
        }
        else
        {
            isGliding = false;
            rb.gravityScale = standardGravity;
        }
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
}