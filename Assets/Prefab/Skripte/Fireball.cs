using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireball : MonoBehaviour
{
[SerializeField] private float speed = 12f;
private Rigidbody2D rb;
private Vector2 direction;
private void Awake()
{
rb = GetComponent<Rigidbody2D>();
}
public void SetDirection(Vector2 newDirection)
{
direction = newDirection.normalized;
Vector3 scale = transform.localScale;
scale.x = direction.x < 0f
? -Mathf.Abs(scale.x)
: Mathf.Abs(scale.x);
transform.localScale = scale;
rb.velocity = direction * speed;
}
private void FixedUpdate()
{
rb.velocity = direction * speed;
}
private void OnTriggerEnter2D(Collider2D other)
{
if (other.CompareTag("Player"))
return;
Destroy(gameObject);
}
}
