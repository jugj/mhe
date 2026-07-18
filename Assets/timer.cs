using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
[SerializeField] private TextMeshProUGUI timerText;
private float timeLeft = 10f;
private void Update()
{
timeLeft -= Time.deltaTime;
timeLeft = Mathf.Max(timeLeft, 0f);
int seconds = Mathf.FloorToInt(timeLeft);
int hundredths = Mathf.FloorToInt((timeLeft - seconds) * 100f);
timerText.text = $"{seconds}.{hundredths:00}";
}
public void ResetTimer()
{
timeLeft = 10f;
}
}
