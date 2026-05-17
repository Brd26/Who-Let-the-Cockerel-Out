using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FirstGround : MonoBehaviour
{
    private Rigidbody rb;

    private void Start()
    {
        // Grab the Rigidbody attached to this object
        rb = GetComponent<Rigidbody>();
        
        if (rb == null)
        {
            Debug.LogWarning("FirstGround script requires a Rigidbody to apply velocity!");
        }
    }

    private void FixedUpdate()
    {
        // Continuously catch up to the Manager's current velocity and multiplier
        if (Manager.Instance != null && rb != null)
        {
            rb.linearVelocity = Manager.Instance.currentVelocity;
        }
    }
}