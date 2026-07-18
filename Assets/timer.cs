using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class timer : MonoBehaviour
{
public TextMeshProUGUI timerText;
private float timeLeft = 10f;
private bool running = true;
void Update()
{
if (!running)
return;
timeLeft -= Time.deltaTime;
if (timeLeft <= 0)
{
timeLeft = 0;
running = false;
}
int seconds = Mathf.FloorToInt(timeLeft);
int hundredths = Mathf.FloorToInt((timeLeft - seconds) * 100);
timerText.text = $"{seconds}.{hundredths:00}";
}
}
