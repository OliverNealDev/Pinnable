using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwayScript : MonoBehaviour
{
    private float MovementSinceLastFrame;

    private Vector3 PreviousPlayerPositonLocal;

    // Start is called before the first frame update
    void Start()
    {
        PreviousPlayerPositonLocal = new Vector3 (0, 0, 0);
    }

    // Update is called once per frame
    void Update() // -0.24 -0.03 when Z = 20
    {
        MovementSinceLastFrame = transform.position.x - PreviousPlayerPositonLocal.x;

        if (PlayerController.playercontroller.PlayerDirection == "Left") // Sways the player left and right with respect to velocity, acceleration, direction
        {
            transform.Rotate(0, 0, (MovementSinceLastFrame * Time.deltaTime) * 1000);
        }
        else if (PlayerController.playercontroller.PlayerDirection == "Right")
        {
            transform.Rotate(0, 0, (MovementSinceLastFrame * Time.deltaTime) * 1000);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }

        PreviousPlayerPositonLocal = transform.position;
    }
}
