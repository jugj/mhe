using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RespawnManager : MonoBehaviour
{
public static RespawnManager Instance;
[SerializeField] private GameObject player;
[SerializeField] private Transform spawnPoint;
private Rigidbody2D playerRigidbody;
private void Awake()
{
Instance = this;
if (player != null)
{
playerRigidbody = player.GetComponent<Rigidbody2D>();
}
}
public void RespawnPlayer()
{
if (player == null)
{
Debug.LogError("Player fehlt im RespawnManager!");
return;
}
if (spawnPoint == null)
{
Debug.LogError("SpawnPoint fehlt im RespawnManager!");
return;
}
if (playerRigidbody != null)
{
playerRigidbody.velocity = Vector2.zero;
playerRigidbody.angularVelocity = 0f;
}
player.transform.position = spawnPoint.position;
Physics2D.SyncTransforms();
Debug.Log("Respawn ausgeführt");
ClockPickup[] clocks = FindObjectsByType<ClockPickup>(
FindObjectsInactive.Include,
FindObjectsSortMode.None
);
foreach (ClockPickup clock in clocks)
{
clock.RespawnClock();
}
}
}