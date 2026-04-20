using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    public float xSpawnRange = 9f;
    public float minY = -6.5f;
    public float maxY = 0f;

    public float minSpawnTime = 3f;
    public float maxSpawnTime = 6f;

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

            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-xSpawnRange, xSpawnRange),
            Random.Range(minY, maxY),
            0
        );

        Instantiate(coinPrefab, spawnPos, Quaternion.identity);
    }
}