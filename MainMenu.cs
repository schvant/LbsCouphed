using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenu : MonoBehaviour
{
    public GameObject Controls;
    public int controolremov = 0;

    //Starts the game
    public void LoadByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
    
    //Truns the game of
    public void exitGame()
    {
        Debug.Log("Turn Game Of");
        Application.Quit();
    }

    //Show the controlls and if pressed twice does not show controlls anymore
    public void Controll()
    {
        Controls.SetActive(true);
        controolremov++;
        if (controolremov >= 2)
        {
            Controls.SetActive(false);
            controolremov = 0;
        }

    }

}
