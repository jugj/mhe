using System.Collections;
using System.Collections.Generic;
using System.Collections;
using System.Collections;
using UnityEngine;
using PlatformerController2D.Runtime.Scripts.Systems;

public class PlayerBounce : MonoBehaviour
{
    private PhysicsHandler2D physicsHandler;

    private void Awake()
    {
        physicsHandler = GetComponent<PhysicsHandler2D>();

        if (physicsHandler == null)
        {
            Debug.LogError("Kein PhysicsHandler2D gefunden!");
        }
    }

    public void Bounce(float bounceSpeed)
    {
        if (physicsHandler == null)
            return;

        Debug.Log("Bounce ausgelöst!");

        physicsHandler.Bounce(bounceSpeed);
    }
}
