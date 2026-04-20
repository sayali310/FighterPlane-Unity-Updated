using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cloud : MonoBehaviour
{
    public float moveSpeed = 1.5f;

    void Update()
    {
        transform.Translate(new Vector3(0, -1, 0) * Time.deltaTime * moveSpeed);

        if (transform.position.y < -7f)
        {
            Destroy(gameObject);
        }
    }
}
