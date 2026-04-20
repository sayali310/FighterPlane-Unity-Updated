using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    public GameObject shieldPowerUpPrefab;

    public float xSpawnRange = 9f;
    public float minY = -3.5f;
    public float maxY = 0f;

    public float minSpawnTime = 5f;
    public float maxSpawnTime = 12f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            SpawnShieldPowerUp();
        }
    }

    void SpawnShieldPowerUp()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-xSpawnRange, xSpawnRange),
            Random.Range(minY, maxY),
            0
        );

        Instantiate(shieldPowerUpPrefab, spawnPos, Quaternion.identity);
        Debug.Log("Shield spawned at: " + spawnPos);
    }
}