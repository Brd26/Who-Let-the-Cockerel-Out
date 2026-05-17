using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Mob Distance Settings")]
    public int maxMobDistance = 3;
    private int currentMobDistance;

    private PlayerAnimation playerAnim;

    void Start()
    {
        currentMobDistance = maxMobDistance;
        playerAnim = GetComponent<PlayerAnimation>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Hit an obstacle
        if (collision.CompareTag("TrashBin"))
        {
            TakeDamage();
            // Optional: Destroy or disable the trash bin so it doesn't hit twice
            collision.gameObject.SetActive(false); 
        }
        // Hit a window to wake people up
        else if (collision.CompareTag("Window"))
        {
            Heal();
            collision.gameObject.SetActive(false);
        }
    }

    void TakeDamage()
    {
        currentMobDistance--;
        playerAnim.TriggerHurtAnimation();

        if (currentMobDistance <= 0)
        {
            Die();
        }
    }

    void Heal()
    {
        if (currentMobDistance < maxMobDistance)
        {
            currentMobDistance++;
            Debug.Log("Woke someone up! Mob fell back.");
        }
    }

    void Die()
    {
        Debug.Log("Caught by the mob! Game Over.");
        // Add Game Over logic here (e.g., stop time, show UI)
        Time.timeScale = 0; 
    }
}