using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemy1Prefab;
    public GameObject enemy2Prefab;
    public GameObject enemy3Prefab;

    public float xSpawnRange = 9f;
    public float spawnHeight = 7f;

    public float enemy1SpawnRate = 2f;
    public float enemy2SpawnRate = 4f;
    public float enemy3SpawnRate = 6f;

    void Start()
    {
        // Enemy 1 spawns faster
        InvokeRepeating("SpawnEnemy1", 1f, enemy1SpawnRate);

        // Enemy 2 spawns slower
        InvokeRepeating("SpawnEnemy2", 2f, enemy2SpawnRate);

        // Enemy 3 spawns even slower (new pattern)
        InvokeRepeating("SpawnEnemy3", 3f, enemy3SpawnRate);
    }

    void SpawnEnemy1()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-xSpawnRange, xSpawnRange), spawnHeight, 0);
        Instantiate(enemy1Prefab, spawnPos, Quaternion.identity);
    }

    void SpawnEnemy2()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-xSpawnRange, xSpawnRange), spawnHeight, 0);
        Instantiate(enemy2Prefab, spawnPos, Quaternion.identity);
    }

    void SpawnEnemy3()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-xSpawnRange, xSpawnRange), spawnHeight, 0);
        Instantiate(enemy3Prefab, spawnPos, Quaternion.identity);
    }
}