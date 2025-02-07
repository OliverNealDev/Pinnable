using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayingCameraManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Camera>().aspect = 16f / 9f; // Forces game to 16:9, the mainstream standard aspect ratio for monitors
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
