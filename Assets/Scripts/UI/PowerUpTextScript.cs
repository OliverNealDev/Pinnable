using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PowerUpTextScript : MonoBehaviour
{
    public TextMeshProUGUI PowerUpText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update() // Updates text to show what power up is active
    {
        if (CollectableSpawnerScript.collectablespawnerscript.isGroundValueActive)
        {
            PowerUpText.text = "Hyper-Cannon";
        }
        else if (CollectableSpawnerScript.collectablespawnerscript.isZeroGravityActive)
        {
            PowerUpText.text = "Low Gravity";
        }
        else if (CollectableSpawnerScript.collectablespawnerscript.isPacManActive)
        {
            PowerUpText.text = "Double Points";
        }
        else
        {
            PowerUpText.text = "";
        }
    }
}
