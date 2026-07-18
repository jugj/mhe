using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawner : MonoBehaviour
{
    // f steht für float
    [SerializeField]
    float y_spawn_pos = 1f;
    [SerializeField]
    float x_spawn_pos = -8f;

    [SerializeField]
    GameObject spieler_active;
    [SerializeField]
    GameObject spielerModell;

    void SpawnSpieler(){
        Vector2 spawnPunkt = new Vector2(x_spawn_pos, y_spawn_pos);
        
    }

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }
}
