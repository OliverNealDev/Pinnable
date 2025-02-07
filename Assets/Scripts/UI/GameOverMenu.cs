using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    private void Start()
    {

    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("Playing"); // Reloads the game scene to restart the round
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Switches to Main Menu
    }
}
