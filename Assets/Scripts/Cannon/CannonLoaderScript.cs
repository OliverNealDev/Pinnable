using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonLoaderScript : MonoBehaviour
{
    [SerializeField] public GameObject MarblePrefab;

    public static CannonLoaderScript cannonloaderscript;
    public bool CannonLoaded;

    public float CannonVelocityInfluence;

    // Start is called before the first frame update
    void Start()
    {
        cannonloaderscript = this;

        CannonLoaded = false;

        CannonVelocityInfluence = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!CannonLoaded && CannonScript.cannonscript.CannonCooldown >= 0.25f)
        {
            Instantiate(MarblePrefab, new Vector2(0, 10), Quaternion.identity);
            CannonLoaded = true;
        }

        if (CannonScript.cannonscript.CannonDirection == "left")
        {
            CannonVelocityInfluence = -(CannonScript.cannonscript.CannonXccel * 1.5f); // Launces the marble sideways with respect to the cannon's velocity
        }
        else if (CannonScript.cannonscript.CannonDirection == "right")
        {
            CannonVelocityInfluence = (CannonScript.cannonscript.CannonXccel * 1.5f); // Launces the marble sideways with respect to the cannon's velocity
        }
        else
        {
            CannonVelocityInfluence = 0;
        }


    }
}
