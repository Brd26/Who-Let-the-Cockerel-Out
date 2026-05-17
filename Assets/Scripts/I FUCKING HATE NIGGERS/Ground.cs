using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Ground : MonoBehaviour
{ 
    [Header("Position Offsets")]
    public float spawnYOffset = 0f;
    public float spawnZOffset = 0f;

    private Rigidbody rb;

    private void Start()
    {
        // Grab the Rigidbody once when the ground spawns to save performance
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // FixedUpdate is the best place to change Rigidbody physics!
        
        // Ensure the Manager exists, then constantly catch up to its current velocity
        if (Manager.Instance != null)
        {
            rb.linearVelocity = Manager.Instance.currentVelocity;
        }
    }
}