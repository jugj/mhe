using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SlimeEnemy : MonoBehaviour
{
[SerializeField] private float bounceForce = 15f;
private void OnCollisionEnter2D(Collision2D collision)
{
if (!collision.gameObject.CompareTag("Player"))
return;
bool hitFromAbove = false;
foreach (ContactPoint2D contact in collision.contacts)
{
if (contact.normal.y < -0.5f)
{
hitFromAbove = true;
break;
}
}
if (hitFromAbove)
{
PlayerBounce playerBounce =
collision.gameObject.GetComponent<PlayerBounce>();
if (playerBounce != null)
{
playerBounce.Bounce(bounceForce);
Destroy(gameObject);
}
}
else
{
LifeManager.Instance.LoseLife();
}
}
}
