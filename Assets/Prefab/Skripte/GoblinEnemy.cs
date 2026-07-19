using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoblinEnemy : MonoBehaviour
{
[Header("Spieler")]
[SerializeField] private Transform player;
[Header("Bewegung")]
[SerializeField] private float moveSpeed = 2f;
[SerializeField] private float chaseDistance = 7f;
[SerializeField] private float attackDistance = 1.2f;
[Header("Animation")]
[SerializeField] private Animator animator;
[SerializeField] private SpriteRenderer spriteRenderer;
private Rigidbody2D rb;
private bool isAttacking;
private void Awake()
{
rb = GetComponent<Rigidbody2D>();
if (animator == null)
animator = GetComponentInChildren<Animator>();
if (spriteRenderer == null)
spriteRenderer = GetComponentInChildren<SpriteRenderer>();
}
private void Start()
{
if (player == null)
{
GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
if (playerObject != null)
player = playerObject.transform;
}
}
private void FixedUpdate()
{
if (player == null)
return;
float distance = Vector2.Distance(transform.position, player.position);
if (distance <= attackDistance)
{
Attack();
}
else if (distance <= chaseDistance)
{
ChasePlayer();
}
else
{
Idle();
}
}
private void ChasePlayer()
{
isAttacking = false;
float direction = Mathf.Sign(player.position.x - transform.position.x);
rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
animator.SetBool("isWalking", true);
animator.SetBool("isAttacking", false);
TurnTowardsPlayer(direction);
}
private void Attack()
{
rb.velocity = new Vector2(0f, rb.velocity.y);
isAttacking = true;
animator.SetBool("isWalking", false);
animator.SetBool("isAttacking", true);
float direction = Mathf.Sign(player.position.x - transform.position.x);
TurnTowardsPlayer(direction);
}
private void Idle()
{
rb.velocity = new Vector2(0f, rb.velocity.y);
isAttacking = false;
animator.SetBool("isWalking", false);
animator.SetBool("isAttacking", false);
}
private void TurnTowardsPlayer(float direction)
{
if (spriteRenderer == null)
return;
spriteRenderer.flipX = direction < 0f;
}
private void OnCollisionEnter2D(Collision2D collision)
{
if (collision.gameObject.CompareTag("Player"))
{
if (LifeManager.Instance != null)
{
LifeManager.Instance.LoseLife();
}
}
}
}
