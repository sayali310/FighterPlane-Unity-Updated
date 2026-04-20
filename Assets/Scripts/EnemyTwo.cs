using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    public float speed = 3f;
    public float waveSpeed = 5f;
    public float waveAmount = 2f;

    private float startX;

    public AudioClip explosionSound;
    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        float x = startX + Mathf.Sin(Time.time * waveSpeed) * waveAmount;
        float y = transform.position.y - speed * Time.deltaTime;

        transform.position = new Vector3(x, y, 0);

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
