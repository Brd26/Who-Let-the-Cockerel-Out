using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] groundPrefabs;

    // --- NEW: Shuffle Bag Variables ---
    private List<GameObject> _shuffleBag = new List<GameObject>();
    private GameObject _lastSpawnedPrefab = null;

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            // Pass the collider that just exited so we can measure exactly where it is
            SpawnNextGround(other);
        }
    }

    private void SpawnNextGround(Collider exitingGround)
    {
        if (groundPrefabs == null || groundPrefabs.Length == 0)
        {
            Debug.LogWarning("No ground prefabs assigned to the Spawner!");
            return;
        }

        // 1. Pick and instantiate the prefab using Shuffle Bag logic
        GameObject prefabToSpawn = GetNextPrefabFromBag();
        GameObject newGround = Instantiate(prefabToSpawn);

        // 2. Get Y and Z offsets
        Ground groundScript = newGround.GetComponent<Ground>();
        float yPos = groundScript != null ? groundScript.spawnYOffset : transform.position.y;
        float zPos = groundScript != null ? groundScript.spawnZOffset : transform.position.z;

        // --- UPDATED STEP 3: Calculate X using Bounds instead of Pivots ---
        
        Collider newCollider = newGround.GetComponent<Collider>();
        
        // Find the absolute right edge of the exiting ground in world space
        float exitingRightEdge = exitingGround.bounds.max.x;
        
        // Calculate the distance from the new ground's pivot to its absolute left edge
        float pivotToLeftEdgeOffset = 0f;
        if (newCollider != null)
        {
            pivotToLeftEdgeOffset = newGround.transform.position.x - newCollider.bounds.min.x;
        }

        // The new position is the old right edge plus the distance to the new ground's pivot
        float xPos = exitingRightEdge + pivotToLeftEdgeOffset;

        // ------------------------------------------------------------------

        // 4. Apply position
        newGround.transform.position = new Vector3(xPos, yPos, zPos);
    }

    // --- NEW: Shuffle Bag Logic Methods ---

    private GameObject GetNextPrefabFromBag()
    {
        // If the bag is empty, it's time to refill and reshuffle
        if (_shuffleBag.Count == 0)
        {
            RefillAndShuffleBag();
        }

        // Pull from the END of the list for better performance O(1)
        int pullIndex = _shuffleBag.Count - 1;
        GameObject selectedPrefab = _shuffleBag[pullIndex];
        
        // Remove it from the bag
        _shuffleBag.RemoveAt(pullIndex);

        // Track what we just spawned to prevent future repeats
        _lastSpawnedPrefab = selectedPrefab;

        return selectedPrefab;
    }

    private void RefillAndShuffleBag()
    {
        // 1. Refill the bag with all available prefabs
        _shuffleBag.AddRange(groundPrefabs);

        // 2. Fisher-Yates Shuffle
        for (int i = 0; i < _shuffleBag.Count; i++)
        {
            int randomIndex = Random.Range(i, _shuffleBag.Count);
            GameObject temp = _shuffleBag[i];
            _shuffleBag[i] = _shuffleBag[randomIndex];
            _shuffleBag[randomIndex] = temp;
        }

        // 3. Anti-Repeat Check
        // If we have more than 1 prefab type, ensure the new first pull isn't the same as the last spawn
        if (groundPrefabs.Length > 1 && _lastSpawnedPrefab != null)
        {
            int nextPullIndex = _shuffleBag.Count - 1; // The item we are about to pull

            if (_shuffleBag[nextPullIndex] == _lastSpawnedPrefab)
            {
                // Swap it with the item at the start of the list so it gets pushed back
                GameObject temp = _shuffleBag[0];
                _shuffleBag[0] = _shuffleBag[nextPullIndex];
                _shuffleBag[nextPullIndex] = temp;
            }
        }
    }
}