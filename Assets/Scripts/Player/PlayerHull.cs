using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHull : MonoBehaviour
{
    [SerializeField] Sprite Left;
    [SerializeField] Sprite Middle;
    [SerializeField] Sprite Right;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((PlayerController.playercontroller.PlayerRotation.z >= -0.15) && (PlayerController.playercontroller.PlayerRotation.z <= 0.15))
        {
            GetComponent<SpriteRenderer>().sprite = Middle;
        }
        if (PlayerController.playercontroller.PlayerRotation.z < -0.15)
        {
            GetComponent<SpriteRenderer>().sprite = Left;
        }
        if (PlayerController.playercontroller.PlayerRotation.z > 0.15)
        {
            GetComponent<SpriteRenderer>().sprite = Right;
        }
    }
}
