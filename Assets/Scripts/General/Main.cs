using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Main : MonoBehaviour
{
    public GameObject Marble;

    public GameObject Cannon;

    //public GameObject PinCountText;
    public GameObject PinComboText;

    public GameObject Player;

    public static Main main;

    public float Gravity;

    public bool RESTART;

    public int DefaultMarblesCollected;
    public int RedMarblesCollected;
    public int GoldMarblesCollected;

    public int DefaultMarblesCollectedAtPointOfComboBroken;
    public int ComboCount;
    public bool ComboBroken;

    public bool RedIntroduced;
    public bool LavaDrillIntroduced;
    public bool HomingPinIntroduced;
    public bool GoldPinIntroduced;

    public float Stopwatch1;
    public float Stopwatch2;
    public int Points;                             // This will be represented through the Score Text
    public string Input2;
    public float PinSpeed;

    // Start is called before the first frame update
    void Start()
    {

        Physics2D.gravity = new Vector3(0, Gravity, 0f);
        LavaDrillIntroduced = false;
        HomingPinIntroduced = false;
        RedIntroduced = false;

        Time.timeScale = 1f;

        main = this;

        Stopwatch1 += 0.5f;

        PinSpeed = 8;
    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Playing")) // Only runs during Game scene as this script persists across scenes
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                PlayerController.playercontroller.PlayerHealth = 0;
            }

            if (Input.GetKeyDown(KeyCode.P) && Input.GetKey(KeyCode.Mouse0)) // Obscure way to "cheat" and gain points, benefits the brief as it's a functioning prototype where
                                                                             // other people in the company can try various timeframes of the game with ease. (each click is a minute worth of time and points)
            {
                Points += 300;
                PlayerController.playercontroller.TimeAlive += 60;
            }

            Stopwatch1 += Time.deltaTime;
            Stopwatch2 += Time.deltaTime;

            if (ComboBroken)
            {
                ComboBroken = false;

                DefaultMarblesCollectedAtPointOfComboBroken = DefaultMarblesCollected;
            }

            ComboCount = DefaultMarblesCollected - DefaultMarblesCollectedAtPointOfComboBroken;

            if (PlayerController.playercontroller.PlayerHealth < 1 && DataPersister.script.Highscore < Points) // Only updates highscore when it's actually going to be visible
            {
                DataPersister.script.Highscore = Points;
            }
        }
    }
}
