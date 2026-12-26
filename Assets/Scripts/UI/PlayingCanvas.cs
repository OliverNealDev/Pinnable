using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayingCanvas : MonoBehaviour
{
    [SerializeField] private GameObject GameOverMenu;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerController.playercontroller.PlayerHealth < 1)
        {
            Round.Over(); // The page shows the score
        }
    }
}
