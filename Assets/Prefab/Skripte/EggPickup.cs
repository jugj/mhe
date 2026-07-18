using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EggPickup : MonoBehaviour
{
[SerializeField] private float duration = 10f;
private bool collected;
private void OnTriggerEnter2D(Collider2D other)
{
if (collected || !other.CompareTag("Player"))
return;
FireballShooter shooter =
other.GetComponentInParent<FireballShooter>();
if (shooter == null)
{
Debug.LogWarning(
"FireballShooter wurde am Player nicht gefunden."
);
return;
}
collected = true;
shooter.ActivateFireballs(duration);
SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
if (spriteRenderer != null)
spriteRenderer.enabled = false;
Collider2D pickupCollider = GetComponent<Collider2D>();
if (pickupCollider != null)
pickupCollider.enabled = false;
Destroy(gameObject);
}
}
