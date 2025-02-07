using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    //public AudioClip CollectSFX;
    [SerializeField] private AudioClip GameOverSFX;
    private bool GameOverTriggered;

    int DefaultMarblesRedeemed;
    int BlueMarblesRedeemed;
    int GoldMarblesRedeemed;
    int RedMarblesRedeemed;

    float RandomFactor;

    // Start is called before the first frame update
    void Start()
    {
        DefaultMarblesRedeemed = 0;
        GoldMarblesRedeemed = 0;
        RedMarblesRedeemed = 0;

        RandomFactor = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerController.playercontroller.PlayerHealth < 1 && !GameOverTriggered) // Plays game over sound when player has died
        {
            gameObject.GetComponent<AudioSource>().clip = GameOverSFX;
            gameObject.GetComponent<AudioSource>().volume = 0.2f;
            gameObject.GetComponent<AudioSource>().Play();

            GameOverTriggered = true;
        }


        if (Main.main.DefaultMarblesCollected > DefaultMarblesRedeemed) // These are used to track when certain marbles are collected for various events
        {
            DefaultMarblesRedeemed += Main.main.DefaultMarblesCollected - DefaultMarblesRedeemed;
        }

        if (Main.main.GoldMarblesCollected > GoldMarblesRedeemed)
        {
            RandomFactor = Random.Range(-1f, 1f);


            GoldMarblesRedeemed += Main.main.GoldMarblesCollected - GoldMarblesRedeemed;
        }

        if (Main.main.RedMarblesCollected > RedMarblesRedeemed)
        {
            RandomFactor = Random.Range(-1f, 1f);
            

            RedMarblesRedeemed += Main.main.RedMarblesCollected - RedMarblesRedeemed;
        }
    }
}
