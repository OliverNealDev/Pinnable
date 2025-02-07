using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {


    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Playing", LoadSceneMode.Single); // Switches to game scene
    }

    public void QuitGame()
    {
        Debug.Log("QUIT");
        Application.Quit(); // Closes the game
    }
}
