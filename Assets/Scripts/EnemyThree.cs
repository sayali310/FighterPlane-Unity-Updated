using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy3 : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float minHorizontalSpeed = -2.5f;
    public float maxHorizontalSpeed = 2.5f;

    private float horizontalSpeed;

    public AudioClip explosionSound;
    void Start()
    {
        horizontalSpeed = Random.Range(minHorizontalSpeed, maxHorizontalSpeed);
    }

    void Update()
    {
        transform.Translate(new Vector3(horizontalSpeed, -moveSpeed, 0) * Time.deltaTime);

        if (transform.position.y < -6.5f || transform.position.x < -10f || transform.position.x > 10f)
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
