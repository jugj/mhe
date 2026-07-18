using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tödlich : MonoBehaviour
{
    public Transform spawnPoint;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Respawn(other.gameObject);
        }
    }

    void Respawn(GameObject player)
    {
        player.transform.position = spawnPoint.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }
}
