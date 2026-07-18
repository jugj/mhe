using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class up : MonoBehaviour
{
[SerializeField] private float height = 0.25f;
[SerializeField] private float speed = 1f;
private Vector3 startPosition;
private void Start()
{
startPosition = transform.position;
}
private void Update()
{
float newY = startPosition.y + Mathf.Sin(Time.time * speed) * height;
transform.position = new Vector3(
startPosition.x,
newY,
startPosition.z
);
}
}
