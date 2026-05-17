using UnityEngine;
using UnityEngine.InputSystem; 

public class Karacivciv : MonoBehaviour
{
    public float jumpForce = 7f;
    public float jumpCut = 0.5f;
    public float flySpeed = -0.5f;

    public bool onGround;
    private bool jumpReleased = true;
    private bool canFly;
    
    public int mode = 1; 
    private int lastMode = 0; // Tracks when the mode changes

    public Transform groundCheck; 
    public float groundDistance = 0.4f; 
    public LayerMask groundMask;

    private Rigidbody rb;

    // --- VISUAL & ANIMATION REFERENCES ---
    public Animator animator;
    public GameObject child1;
    public GameObject child2;
    public GameObject child3;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Reset fly ability when we touch the ground
        if (onGround)
        {
            canFly = false;
        }

        // jump
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && onGround)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }
        
        // jumpcut
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y * jumpCut, rb.linearVelocity.z);
        }
        
        // fly
        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed && canFly && !onGround)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, flySpeed, rb.linearVelocity.z);
        }

        // lock jumpReleased
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpReleased = false;
        }

        // unlock jumpReleased and canFly
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            jumpReleased = true;
            canFly = true; 
        }

        // --- MODE LOGIC ---
        if (onGround)
        {
            mode = 1; 
        }
        else if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed && canFly)
        {
            mode = 3; 
        }
        else
        {
            mode = 2; 
        }

        // --- UPDATE VISUALS ONLY WHEN MODE CHANGES ---
        if (mode != lastMode)
        {
            UpdateVisuals();
            lastMode = mode;
        }
    }

    void FixedUpdate()
    {
        onGround = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
    }

    void UpdateVisuals()
    {
        if (mode == 1)
        {
            // Re-enable Animator so your saved .anim file handles switching 1 and 2
            if (animator != null) animator.enabled = true;
            child3.SetActive(false); // Make sure 3 stays hidden
        }
        else if (mode == 2)
        {
            // Disable Animator so it stops overriding our manual changes
            if (animator != null) animator.enabled = false;
            child1.SetActive(true);
            child2.SetActive(false);
            child3.SetActive(false);
        }
        else if (mode == 3)
        {
            // Disable Animator
            if (animator != null) animator.enabled = false;
            child1.SetActive(false);
            child2.SetActive(false);
            child3.SetActive(true);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}