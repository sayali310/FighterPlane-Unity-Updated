using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 3f;
    public AudioClip explosionSound;

    void Update()
    {
        transform.Translate(new Vector3(0, -1, 0) * Time.deltaTime * moveSpeed);

        if (transform.position.y < -6.5f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();

            if (player != null)
            {
                player.TakeDamage();
            }

            PlayExplosion();
            Destroy(gameObject);
        }
    }

    void PlayExplosion()
    {
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        }
    }
}