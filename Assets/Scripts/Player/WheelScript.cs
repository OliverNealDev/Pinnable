using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelScript : MonoBehaviour
{
    float PlayerPositionTracker;

    public Vector3 WheelPosition;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        gameObject.transform.Rotate(0, 0, -(PlayerController.playercontroller.PlayerPosition.x - PlayerPositionTracker) * 200); // Rotates wheel as the player moves left and right
        PlayerPositionTracker = PlayerController.playercontroller.PlayerPosition.x;
    }
}
