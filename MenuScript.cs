using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    // Variables
    public GameObject GameOverScreen;
    
    // Shows game over screen
    public void GameOver()
    {
        GameOverScreen.SetActive(true);
    }
    // Restarts
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    // Goes to Main Menu Scene
    public void MainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
