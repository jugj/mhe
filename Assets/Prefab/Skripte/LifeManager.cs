using System.Collections;
using System.Collections.Generic;
using System.Collections;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class LifeManager : MonoBehaviour
{
public static LifeManager Instance;
[Header("Leben")]
[SerializeField] private Image[] lifeImages;
[SerializeField] private int lives = 3;
[Header("Unverwundbarkeit")]
[SerializeField] private float invincibleTime = 3f;
[SerializeField] private float blinkSpeed = 0.15f;
[SerializeField] private GameObject player;
private bool isInvincible;
private SpriteRenderer[] playerSprites;
private Coroutine blinkCoroutine;
private void Awake()
{
Instance = this;
}
private void Start()
{
playerSprites = player.GetComponentsInChildren<SpriteRenderer>(true);
UpdateLivesUI();
}
public void LoseLife()
{
if (isInvincible)
return;
lives--;
UpdateLivesUI();
if (lives <= 0)
{
StopBlinking();
Debug.Log("Alle Leben verloren – Respawn wird ausgelöst.");
RespawnManager respawnManager =
FindFirstObjectByType<RespawnManager>();
if (respawnManager != null)
{
respawnManager.RespawnPlayer();
}
else
{
Debug.LogError("Kein RespawnManager in der Szene gefunden!");
}
lives = 3;
UpdateLivesUI();
return;
}
blinkCoroutine = StartCoroutine(InvincibilityBlink());
}

private IEnumerator InvincibilityBlink()
{
isInvincible = true;
float endTime = Time.realtimeSinceStartup + invincibleTime;
while (Time.realtimeSinceStartup < endTime)
{
SetPlayerAlpha(0.3f);
yield return new WaitForSecondsRealtime(blinkSpeed);
SetPlayerAlpha(1f);
yield return new WaitForSecondsRealtime(blinkSpeed);
}
SetPlayerAlpha(1f);
isInvincible = false;
blinkCoroutine = null;
}
private void SetPlayerAlpha(float alpha)
{
foreach (SpriteRenderer spriteRenderer in playerSprites)
{
Color color = spriteRenderer.color;
color.a = alpha;
spriteRenderer.color = color;
}
}
private void StopBlinking()
{
if (blinkCoroutine != null)
{
StopCoroutine(blinkCoroutine);
blinkCoroutine = null;
}
SetPlayerAlpha(1f);
isInvincible = false;
}
private void UpdateLivesUI()
{
for (int i = 0; i < lifeImages.Length; i++)
{
lifeImages[i].enabled = i < lives;
}
}
}

