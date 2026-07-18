using System.Collections;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class MoneyBagPickup : MonoBehaviour
{
[SerializeField] private CoinManager coinManager;
[SerializeField] private AudioSource audioSource;
[SerializeField] private float duration = 10f;
private bool collected;
private void OnTriggerEnter2D(Collider2D other)
{
if (collected || !other.CompareTag("Player"))
return;
collected = true;
coinManager.ActivateDoubleCoins(duration);
SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
if (spriteRenderer != null)
spriteRenderer.enabled = false;
Collider2D pickupCollider = GetComponent<Collider2D>();
if (pickupCollider != null)
pickupCollider.enabled = false;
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
