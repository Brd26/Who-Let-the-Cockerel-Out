using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawn Preferences")]
    public GameObject trashBinPrefab;
    public GameObject windowPrefab;
    
    [Header("Spawn Points")]
    public Transform[] groundSpawnPoints; // Assign empty GameObjects on the ground
    public Transform[] wallSpawnPoints;   // Assign empty GameObjects high up on walls

    void Start()
    {
        SpawnObstacles();
    }

    void SpawnObstacles()
    {
        // Randomly spawn trash bins on the ground
        foreach (Transform point in groundSpawnPoints)
        {
            if (Random.value > 0.5f) // 50% chance to spawn
            {
                Instantiate(trashBinPrefab, point.position, Quaternion.identity, transform);
            }
        }

        // Randomly spawn windows on the walls
        foreach (Transform point in wallSpawnPoints)
        {
            if (Random.value > 0.6f) // 40% chance to spawn a window
            {
                Instantiate(windowPrefab, point.position, Quaternion.identity, transform);
            }
        }
    }
}