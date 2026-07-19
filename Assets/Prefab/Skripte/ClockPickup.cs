using System.Collections;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
public class ClockPickup : MonoBehaviour
{
[SerializeField] private Timer timer;
[SerializeField] private AudioSource audioSource;
private bool collected;
private SpriteRenderer spriteRenderer;
private Collider2D clockCollider;
private void Awake()
{
spriteRenderer = GetComponent<SpriteRenderer>();
clockCollider = GetComponent<Collider2D>();
}
private void OnTriggerEnter2D(Collider2D other)
{
if (collected || !other.CompareTag("Player"))
return;
collected = true;
if (timer != null)
{
timer.ResetTimer();
}
spriteRenderer.enabled = false;
clockCollider.enabled = false;
if (audioSource != null && audioSource.clip != null)
{
audioSource.Play();
}
}
public void RespawnClock()
{
collected = false;
spriteRenderer.enabled = true;
clockCollider.enabled = true;
}
}
