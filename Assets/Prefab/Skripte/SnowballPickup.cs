using System.Collections;
using System.Collections.Generic;
using PlatformerController2D.Runtime.Scripts.Player;
using UnityEngine;

public class SnowballPickup : MonoBehaviour
{
[SerializeField] private float duration = 10f;
[SerializeField] private AudioSource audioSource;
private bool collected;
private void OnTriggerEnter2D(Collider2D other)
{
if (collected || !other.CompareTag("Player"))
return;
PlayerController playerController =
other.GetComponentInParent<PlayerController>();
if (playerController == null)
{
Debug.LogWarning("PlayerController wurde am Spieler nicht gefunden.");
return;
}
collected = true;
playerController.ActivateSliding(duration);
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

