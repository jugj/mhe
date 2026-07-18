using System.Collections;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
[SerializeField] private TextMeshProUGUI coinText;
private int coins = 0;
private int coinMultiplier = 1;
private Coroutine doubleCoinsCoroutine;
private void Start()
{
UpdateUI();
}
public void AddCoin()
{
coins += coinMultiplier;
UpdateUI();
}
public void ActivateDoubleCoins(float duration)
{
if (doubleCoinsCoroutine != null)
{
StopCoroutine(doubleCoinsCoroutine);
}
doubleCoinsCoroutine = StartCoroutine(DoubleCoinsRoutine(duration));
}
private IEnumerator DoubleCoinsRoutine(float duration)
{
coinMultiplier = 2;
yield return new WaitForSeconds(duration);
coinMultiplier = 1;
doubleCoinsCoroutine = null;
}
private void UpdateUI()
{
coinText.text = "Coins: " + coins;
}
}


