using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingMonster : MonoBehaviour
{
[SerializeField] private Transform pointA;
[SerializeField] private Transform pointB;
[SerializeField] private float speed = 2f;
private Transform target;
private void Start()
{
target = pointB;
}
private void Update()
{
transform.position = Vector2.MoveTowards(
transform.position,
target.position,
speed * Time.deltaTime);
if (Vector2.Distance(transform.position, target.position) < 0.05f)
{
target = target == pointA ? pointB : pointA;
// Flugrichtung spiegeln
Vector3 scale = transform.localScale;
scale.x *= -1;
transform.localScale = scale;
}
}
private void OnCollisionEnter2D(Collision2D collision)
{
if (collision.gameObject.CompareTag("Player"))
{
LifeManager.Instance.LoseLife();
}
}
}
