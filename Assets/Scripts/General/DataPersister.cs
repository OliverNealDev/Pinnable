using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataPersister : MonoBehaviour
{
    public static DataPersister script;

    public int Highscore;

    public float MusicVolume;
    public float SFXVolume;

    private float SceneSwitchDelay;

    // Start is called before the first frame update

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        script = this;

        MusicVolume = 1;
        SFXVolume = 1;

        Highscore = PlayerPrefs.GetInt("Highscore");
        SceneManager.LoadScene("Playing"); // On the web the game opens on itself, with no menu
    }
    
    // Update is called once per frame
    void Update()
    {
        SceneSwitchDelay += Time.deltaTime;

        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Playing"))
        {
            if (PlayerController.playercontroller.PlayerHealth < 1 && Highscore < Main.main.Points) // Only updates highscore when it's actually going to be visible
            {
                Highscore = Main.main.Points;
            }


        }
    }
}
