using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostEnemy : MonoBehaviour
{
[Header("Bewegungsbereich")]
[SerializeField] private Transform movementCenter;
[SerializeField] private float radius = 4f;
[SerializeField] private float speed = 2f;
private Vector2 target;
private void Start()
{
ChooseNewTarget();
}
private void Update()
{
transform.position = Vector2.MoveTowards(
transform.position,
target,
speed * Time.deltaTime);
if (Vector2.Distance(transform.position, target) < 0.1f)
{
ChooseNewTarget();
}
}
private void ChooseNewTarget()
{
Vector2 random = Random.insideUnitCircle * radius;
target = (Vector2)movementCenter.position + random;
}
private void OnTriggerEnter2D(Collider2D other)
{
if (other.CompareTag("Player"))
{
LifeManager.Instance.LoseLife();
}
}
}
