using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    private GameObject defaultMenu;
    private GameObject audioMenu;
    private GameObject controlsMenu;
    
    private bool menuActive;

    void Start(){
        //get the child menu pages from the main menu container 
        //DON'T MESS WITH THE MENU ORDER!!! This will be a prefab
        //so PLEASE don't mess with it
        defaultMenu = pauseMenu.transform.GetChild(0).gameObject;
        audioMenu = pauseMenu.transform.GetChild(1).gameObject;
        controlsMenu = pauseMenu.transform.GetChild(2).gameObject;
        //we want the menu to start off hidden, and the timeScale to start off at 1
        menuActive = false;
        resume();
    }

    void Update(){
        //wait for escape key to be pressed:
        if (Input.GetKeyDown(KeyCode.Escape)){
            if (menuActive){
                resume();
            }
            else {
                pause();
            }
        }
    }

    public void pause(){
        //Make the menu show up
        // later can add animations for this
        //set it to the main page and not a subpage
        menuActive = true;
        defaultMenu.SetActive(true);
        audioMenu.SetActive(false);
        controlsMenu.SetActive(false);
        Time.timeScale = 0f;
    }

    public void resume(){
        menuActive = false;
        defaultMenu.SetActive(false);
        audioMenu.SetActive(false);
        controlsMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Home(string sceneID){
        //go back to main menu/title screen
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneID);
    }

    public void Back(){
        //go back to main pause menu page
        defaultMenu.SetActive(true);
        audioMenu.SetActive(false);
        controlsMenu.SetActive(false);
    }

    public void toAudio(){
        //go to audio subpage
        //can add transition animation here later
        defaultMenu.SetActive(false);
        audioMenu.SetActive(true);
        controlsMenu.SetActive(false);
    }

    public void toControls(){
        //go to controls subpage
        //can add transition animation here later
        defaultMenu.SetActive(false);
        audioMenu.SetActive(false);
        controlsMenu.SetActive(true);
    }

}
