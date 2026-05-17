using UnityEngine;

public class Manager : MonoBehaviour
{
    // The Singleton instance so other scripts can instantly find this Manager
    public static Manager Instance;

    [Header("Velocity Settings")]
    [Tooltip("The speed the game starts at.")]
    public Vector3 startVelocity = new Vector3(-10f, 0f, 0f);
    
    [Tooltip("How much the multiplier increases per second.")]
    public float multiplierIncreaseRate = 0.02f; 
    
    [HideInInspector] public float currentMultiplier = 1f;
    [HideInInspector] public Vector3 currentVelocity;

    [Header("Score Settings")]
    public float score = 0f;
    [Tooltip("Base score gained per second.")]
    public float scorePerSecond = 10f; 

    private void Awake()
    {
        // Set up the Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        // 1. Increase the multiplier over time
        currentMultiplier += multiplierIncreaseRate * Time.deltaTime;

        // 2. Calculate the exact velocity for this exact moment
        currentVelocity = startVelocity * currentMultiplier;

        // 3. Increase the score (multiplying the score gain so you get points faster as it speeds up!)
        score += (scorePerSecond * currentMultiplier) * Time.deltaTime;
    }
}