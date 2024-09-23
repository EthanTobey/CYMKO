using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public void Awake(){
        //reset audio on game start
        if (!StaticGameState.gameStarted){
            StaticGameState.ResetAudio();
        }
    }

    public void PlayButton()
    {
        StaticGameState.gameStarted = true;
        Debug.Log("Play");
        SceneManager.LoadScene("TestScene");
    }

    public void QuitButton()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
