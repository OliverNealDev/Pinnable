using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Conveyor : MonoBehaviour
{
    [SerializeField] public float Conveyorspeed;

    // Start is called before the first frame update
    void Start()
    {
        Conveyorspeed = 0.8f;

        transform.position = new Vector3(0.25f, transform.position.y, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.rotation.z == 180) // Figures out which direction it's intended to move in
        {
            transform.Translate(-(Conveyorspeed * Time.deltaTime), 0, 0); // Animates the conveyor left
        }
        else
        {
            transform.Translate(Conveyorspeed * Time.deltaTime, 0, 0); // Animates the conveyor right
        }

        if (transform.position.x > 0.75f || transform.position.x < -0.75f) // Seamlessly jitters backwards to create a convincing conveyor animation loop
        {
            transform.position = new Vector3(0.25f, transform.position.y, 0);
        }
    }
}
