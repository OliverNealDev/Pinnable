using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinSpawnScript : MonoBehaviour
{
    [SerializeField] private GameObject PinPrefab;

    public static PinSpawnScript script;

    public Sprite DefaultPin;
    public Sprite BluePin;
    public Sprite GreenPin;
    public Sprite RedPin;

    int PinNumber = 0;
    float PinSpawner1Timer = 99;
    float PinSpawner2Timer = 99;
    float PinSpawner3Timer = 99;

    float PinWaitThreshold;

    // Start is called before the first frame update
    void Start()
    {
        script = this;

        for (int PinNumber = 0; PinNumber < 64; PinNumber++) // Efficient code for-loop that spawns the pins systematically across the screen when the game starts. Nothing major but I'm particularly proud of this
        {
            if (PinNumber < 21)
            {
                Instantiate(PinPrefab, new Vector2((PinNumber - 10.5f), 2), Quaternion.identity);
            }
            else if (PinNumber < 43)
            {
                Instantiate(PinPrefab, new Vector2((PinNumber - 32f), 1), Quaternion.identity);
            }
            else
            {
                Instantiate(PinPrefab, new Vector2((PinNumber - 53.5f), 0), Quaternion.identity);
            }
        }






    }

    // Update is called once per frame
    void Update()
    {
        PinSpawner1Timer += Time.deltaTime;
        PinSpawner2Timer += Time.deltaTime;
        PinSpawner3Timer += Time.deltaTime;

        PinWaitThreshold = 10f / Main.main.PinSpeed;

        if (PinSpawner1Timer >= PinWaitThreshold) // 10 points = 1 second interval // 20 points = 0.5 second interval
        {
            Instantiate(PinPrefab, new Vector2(-11.25f, 2), Quaternion.identity);
            PinSpawner1Timer = 0;

        }
        if (PinSpawner2Timer >= PinWaitThreshold)
        {
            Instantiate(PinPrefab, new Vector2(10.75f, 1), Quaternion.identity);
            PinSpawner2Timer = 0;
        }
        if (PinSpawner3Timer >= PinWaitThreshold)
        {
            Instantiate(PinPrefab, new Vector2(-11.25f, 0), Quaternion.identity);
            PinSpawner3Timer = 0;
        }
    }
}
