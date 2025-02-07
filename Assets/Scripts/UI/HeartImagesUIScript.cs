using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartImagesUIScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update() // Removes heart (battery) icons when health is slowly reduced across the round
    {
        if (gameObject.name == "HeartImage1")
        {
            if (PlayerController.playercontroller.PlayerHealth < 1)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
        if (gameObject.name == "HeartImage2")
        {
            if (PlayerController.playercontroller.PlayerHealth < 2)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
        if (gameObject.name == "HeartImage3")
        {
            if (PlayerController.playercontroller.PlayerHealth < 3)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
    }
}
