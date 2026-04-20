using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    public GameObject cloudPrefab;

    public float xSpawnRange = 9f;
    public float spawnHeight = 7f;

    public float minSpawnTime = 1.5f;
    public float maxSpawnTime = 3.5f;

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

            SpawnCloud();
        }
    }

    void SpawnCloud()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-xSpawnRange, xSpawnRange),
            spawnHeight,
            0
        );

        GameObject cloud = Instantiate(cloudPrefab, spawnPos, Quaternion.identity);

        // RANDOM SCALE (smaller, controlled)
        float randomScale = Random.Range(0.2f, 0.5f);
        cloud.transform.localScale = new Vector3(randomScale, randomScale, 1f);

        // RANDOM SPEED(slow, natural)
        Cloud cloudScript = cloud.GetComponent<Cloud>();
        if (cloudScript != null)
        {
            cloudScript.moveSpeed = Random.Range(0.8f, 2f);
        }

        // slight transparency (soft clouds)
        SpriteRenderer sr = cloud.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color color = sr.color;
            color.a = Random.Range(0.5f, 0.8f); // semi-transparent
            sr.color = color;
        }
    }
}