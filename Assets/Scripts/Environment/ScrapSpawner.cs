using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Unity.Mathematics;

public class ScrapSpawner : MonoBehaviour
{
    [SerializeField] private GameObject ScrapPrefab;

    private float TimeSinceLastScrapSpawned;
    private float TimeUntilNextScrap;

    // Start is called before the first frame update
    void Start()
    {
        TimeUntilNextScrap = 1;
    }

    // Update is called once per frame
    void Update()
    {
        TimeSinceLastScrapSpawned += Time.deltaTime;

        if (TimeSinceLastScrapSpawned >= TimeUntilNextScrap)
        {
            TimeSinceLastScrapSpawned = 0;
            Instantiate(ScrapPrefab);
            TimeUntilNextScrap = 1 - (Main.main.Points / 10000f); // Scrap debris spawn rate increases throughout the round
            if (TimeUntilNextScrap <= 0.1)
            {
                TimeUntilNextScrap = 0.1f;
            }
        }
    }
}
