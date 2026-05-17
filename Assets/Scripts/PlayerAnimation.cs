using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerController))]
public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private PlayerController controller;
    private Rigidbody2D rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        anim.SetBool("IsGrounded", controller.isGrounded);
        anim.SetBool("IsGliding", controller.isGliding);
        anim.SetFloat("YVelocity", rb.linearVelocity.y);
    }

    // Call this from the Health script when taking damage
    public void TriggerHurtAnimation()
    {
        anim.SetTrigger("Hurt");
    }
}