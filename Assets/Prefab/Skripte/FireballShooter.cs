using System.Collections;
using System.Collections.Generic;
using System.Collections;
using System.Collections;
using UnityEngine;
public class FireballShooter : MonoBehaviour
{
[Header("References")]
[SerializeField] private GameObject fireballPrefab;
[SerializeField] private Transform firePoint;
[SerializeField] private Transform playerSprite;
[Header("Settings")]
[SerializeField] private KeyCode shootKey = KeyCode.F;
[SerializeField] private float shotCooldown = 0.4f;
private bool canShootFireballs;
private bool shotReady = true;
private Coroutine powerupCoroutine;
private void Update()
{
if (!canShootFireballs)
return;
if (Input.GetKeyDown(shootKey) && shotReady)
{
Shoot();
}
}
public void ActivateFireballs(float duration)
{
if (powerupCoroutine != null)
{
StopCoroutine(powerupCoroutine);
}
powerupCoroutine = StartCoroutine(FireballPowerupRoutine(duration));
}
private IEnumerator FireballPowerupRoutine(float duration)
{
canShootFireballs = true;
yield return new WaitForSecondsRealtime(duration);
canShootFireballs = false;
powerupCoroutine = null;
}
private void Shoot()
{
bool facingRight = playerSprite.lossyScale.x > 0f;
Vector2 direction = facingRight
? Vector2.right
: Vector2.left;
GameObject newFireball = Instantiate(
fireballPrefab,
firePoint.position,
Quaternion.identity
);
Fireball fireball = newFireball.GetComponent<Fireball>();
if (fireball != null)
{
fireball.SetDirection(direction);
}
StartCoroutine(ShotCooldownRoutine());
}

private IEnumerator ShotCooldownRoutine()
{
shotReady = false;
yield return new WaitForSecondsRealtime(shotCooldown);
shotReady = true;
}
}
//67