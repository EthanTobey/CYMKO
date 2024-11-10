using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    protected GameObject defaultMenu;
    protected GameObject audioMenu;
    protected GameObject controlsMenu;    
    protected bool menuActive;

    protected virtual void Start(){
        //get the child menu pages from the main menu container 
        //DON'T MESS WITH THE MENU ORDER!!! This will be a prefab
        //so PLEASE don't mess with it
        defaultMenu = this.transform.GetChild(0).gameObject;
        audioMenu = this.transform.GetChild(1).gameObject;
        controlsMenu = this.transform.GetChild(2).gameObject;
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

    public virtual void pause(){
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
        if (sceneID == "Hub" && StaticGameState.getBossRoomUnlocked(8) && StaticGameState.colorsUnlocked < 4) { // colorsUnlocked == 4 when game boss is defeated
            sceneID = "ScientistBossRoom"; // boss takes over the hub until defeated
        }
        SceneManager.LoadScene(sceneID);
    }

    public virtual void Back(){
        //go back to main pause menu page
        defaultMenu.SetActive(true);
        audioMenu.SetActive(false);
        controlsMenu.SetActive(false);
    }

    public virtual void toAudio(){
        //go to audio subpage
        //can add transition animation here later
        defaultMenu.SetActive(false);
        audioMenu.SetActive(true);
        controlsMenu.SetActive(false);
    }

    public virtual void toControls(){
        //go to controls subpage
        //can add transition animation here later
        defaultMenu.SetActive(false);
        audioMenu.SetActive(false);
        controlsMenu.SetActive(true);
    }

}
