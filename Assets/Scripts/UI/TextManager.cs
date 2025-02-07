using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreText : MonoBehaviour
{
    public TextMeshProUGUI DefaultMarblesCollectedText;
    public TextMeshProUGUI PointsText;
    public TextMeshProUGUI ComboText;

    public TextMeshProUGUI YouDiedText;
    public TextMeshProUGUI GameOverHighscoreText;
    public TextMeshProUGUI MainMenuHighscoreText;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Playing")) // Only runs during Game scene as this script persists across scenes
        {
            PointsText.text = "Score: " + Convert.ToString(Main.main.Points);       // Updates text to show Points score
            DefaultMarblesCollectedText.text = Convert.ToString(Main.main.DefaultMarblesCollected);       // Updates text to show Points score
            ComboText.text = "x" + Convert.ToString(Main.main.ComboCount) + " Combo";       // Updates text to show Points score

            if (PlayerController.playercontroller.PlayerHealth < 1) // Shows score and highscore on death screen
            {
                YouDiedText.text = "Score:<br>" + Main.main.Points;
                GameOverHighscoreText.text = "Highscore:<br>" + DataPersister.script.Highscore;
            }
        }
        else
        {
            MainMenuHighscoreText.text = "Highscore: " + DataPersister.script.Highscore;
        }
    }
}
