using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Destroyer : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        // Check if the object leaving the trigger is tagged "Ground"
        if (other.CompareTag("Ground"))
        {
            // Destroy the entire ground GameObject to free up memory
            Destroy(other.gameObject);
        }
    }
}