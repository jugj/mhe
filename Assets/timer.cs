using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;
using TMPro;
public class Timer : MonoBehaviour
{
[SerializeField] private TextMeshProUGUI timerText;
private float timeLeft = 10f;
private void Update()
{
timeLeft -= Time.deltaTime;
timeLeft = Mathf.Max(timeLeft, 0f);
if (timeLeft <= 0f)
{
FindFirstObjectByType<RespawnManager>().RespawnPlayer();
ResetTimer();
}
int seconds = Mathf.FloorToInt(timeLeft);
int hundredths = Mathf.FloorToInt((timeLeft - seconds) * 100f);
timerText.text = $"{seconds}.{hundredths:00}";
}
public void ResetTimer()
{
timeLeft = 10f;
}
}
