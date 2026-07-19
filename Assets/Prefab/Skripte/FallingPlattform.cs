using System.Collections;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
[SerializeField] private float disappearDelay = 0.5f;
[SerializeField] private float respawnTime = 2f;
private Collider2D platformCollider;
private SpriteRenderer spriteRenderer;
private bool triggered = false;
private void Awake()
{
platformCollider = GetComponent<Collider2D>();
spriteRenderer = GetComponent<SpriteRenderer>();
}
private void OnCollisionEnter2D(Collision2D collision)
{
if (triggered)
return;
if (collision.gameObject.CompareTag("Player"))
{
triggered = true;
StartCoroutine(DisappearRoutine());
}
}
private IEnumerator DisappearRoutine()
{
yield return new WaitForSeconds(disappearDelay);
platformCollider.enabled = false;
spriteRenderer.enabled = false;
yield return new WaitForSeconds(respawnTime);
platformCollider.enabled = true;
spriteRenderer.enabled = true;
triggered = false;
}
}
