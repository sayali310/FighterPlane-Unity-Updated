using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;
    public GameObject explosionPrefab;
    public AudioClip explosionSound;

    public Player player; // reference to player

    void Update()
    {
        transform.Translate(new Vector3(0, 1, 0) * Time.deltaTime * speed);

        if (transform.position.y > 6.5f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, other.transform.position, 1f);
            }

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
            }

            if (player != null)
            {
                player.AddScore(10);
            }

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}