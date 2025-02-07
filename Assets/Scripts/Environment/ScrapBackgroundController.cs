using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Unity.Mathematics;

public class ScrapBackgroundConroller : MonoBehaviour
{
    private float TimeSinceLastScrapSpawned;
    private float TimeUntilNextScrap;

    // Start is called before the first frame update
    void Start()
    {
        TimeUntilNextScrap = 1;
        transform.position = new Vector3(0, -12, 0);
    }

    // Update is called once per frame
    void Update()
    {
        TimeSinceLastScrapSpawned += Time.deltaTime;

        if (TimeSinceLastScrapSpawned >= TimeUntilNextScrap)
        {
            TimeSinceLastScrapSpawned = 0;

            if (transform.position.y > 1.36f)
            {
                transform.position = new Vector3(0, 1.36f, 0);
            }
            else
            {
                transform.position += new Vector3(0, 0.05f, 0); // Slowly moves background upwards throughout the round
            }

            TimeUntilNextScrap = 1 - (Main.main.Points / 10000f);
            if (TimeUntilNextScrap <= 0.1)
            {
                TimeUntilNextScrap = 0.1f;
            }
        }
    }
}
