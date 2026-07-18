using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
[SerializeField] private CoinManager coinManager;
[SerializeField] private AudioSource audioSource;
private bool collected;
private void OnTriggerEnter2D(Collider2D other)
{
if (collected || !other.CompareTag("Player"))
return;
collected = true;
coinManager.AddCoin();
GetComponent<SpriteRenderer>().enabled = false;
GetComponent<Collider2D>().enabled = false;
if (audioSource != null && audioSource.clip != null)
{
audioSource.Play();
Destroy(gameObject, audioSource.clip.length);
}
else
{
Destroy(gameObject);
}
}
}

