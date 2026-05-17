using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Generation Settings")]
    public Transform player;
    public GameObject[] groundPrefabs; // Array of different ground segments
    public float segmentLength = 20f; // Length of one ground prefab
    public int segmentsOnScreen = 4;
    
    private float spawnX = 0f;
    private Queue<GameObject> activeSegments = new Queue<GameObject>();

    void Start()
    {
        // Initial spawning
        for (int i = 0; i < segmentsOnScreen; i++)
        {
            SpawnSegment(0); // Spawn basic segment first
        }
    }

    void Update()
    {
        // If the player has moved far enough, spawn a new segment and delete the oldest one
        if (player.position.x > spawnX - (segmentsOnScreen * segmentLength))
        {
            SpawnSegment(Random.Range(0, groundPrefabs.Length));
            DeleteOldestSegment();
        }
    }

    void SpawnSegment(int prefabIndex)
    {
        GameObject segment = Instantiate(groundPrefabs[prefabIndex], new Vector2(spawnX, 0), Quaternion.identity);
        activeSegments.Enqueue(segment);
        spawnX += segmentLength;
    }

    void DeleteOldestSegment()
    {
        GameObject oldestSegment = activeSegments.Dequeue();
        Destroy(oldestSegment);
    }
}