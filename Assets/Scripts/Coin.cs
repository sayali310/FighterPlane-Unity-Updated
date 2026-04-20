using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public float lifetime = 3f;
    public AudioClip pickupSound;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Coin picked up");

            Player player = other.GetComponent<Player>();

            if (player != null)
            {
                player.AddScore(1);
            }

            if (pickupSound != null)
            {
                Debug.Log("Coin sound played");
                AudioSource.PlayClipAtPoint(pickupSound, transform.position, 1f);
            }
            else
            {
                Debug.Log("Pickup sound is NULL");
            }

            Destroy(gameObject);
        }
    }
}