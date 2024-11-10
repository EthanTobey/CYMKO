using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Reflection;
using TMPro;

public class MainMenu : PauseMenu
{

    [SerializeField] private ScriptableMoveStats moveStats;
    private static List<string> keyNames = new List<string> {"MeleeKey", "ColorKey", "JumpKey", "ColorCycleKey", "CyanKey", "YellowKey", "MagentaKey", };

    public void Awake(){
        //reset audio on game start
        if (!StaticGameState.gameStarted){
            StaticGameState.ResetAudio();
            ResetKeybindings();
            cycleDropReset();
            controlSchemeReset();
        }
    }

    void Start(){
        //get the child menu pages from the main menu container 
        //DON'T MESS WITH THE MENU ORDER!!! This will be a prefab
        //so PLEASE don't mess with it
        defaultMenu = this.transform.GetChild(1).gameObject;
        audioMenu = this.transform.GetChild(2).gameObject;
        controlsMenu = this.transform.GetChild(3).gameObject;
        //we want the menu to start off hidden, and the timeScale to start off at 1
        pause();
    }

    public void Update(){

    }

    public void PlayButton()
    {
        //StaticGameState.gameStarted = true;
        Debug.Log("Play");
        if (StaticGameState.getBossRoomUnlocked(8) && StaticGameState.colorsUnlocked < 4) { // colorsUnlocked == 4 when game boss is defeated
            SceneManager.LoadScene("ScientistBossRoom"); // boss takes over the hub until defeated
            return;
        }
        SceneManager.LoadScene("Hub");
    }

    public void QuitButton()
    {
        Debug.Log("Quit");
        Application.Quit();
    }


    private void ResetKeybindings(){
        for (int i=0; i<keyNames.Count; i++){
            FieldInfo field = moveStats.GetType().GetField(keyNames[i], BindingFlags.Public | BindingFlags.Instance);

            string keyString = PlayerPrefs.GetString(keyNames[i]);
            KeyCode keyCode = GetKeyCodeFromString(keyString);

            if (keyCode != KeyCode.None) {
                field.SetValue(moveStats, keyCode);
            }
            else {
                PlayerPrefs.SetString(keyNames[i], field.GetValue(moveStats).ToString()); //set player prefs the first time
            }
        }


    }


    private KeyCode GetKeyCodeFromString(string keyName)
    {
        try {
            // Parse the string to a KeyCode
            return (KeyCode)System.Enum.Parse(typeof(KeyCode), keyName, true);
        } catch {
            // Return KeyCode.None if the key is not found
            return KeyCode.None;
        }
    }

    private KeyCode checkForSpecialKeys(string keyString){
        switch (keyString){
            case "L Mouse": return KeyCode.Mouse0;
            case "R Mouse": return KeyCode.Mouse1;
            case "Mid Mouse": return KeyCode.Mouse2;
            case "Space": return KeyCode.Space;
            case "U Arrow": return KeyCode.UpArrow;
            case "D Arrow": return KeyCode.DownArrow;
            case "L Arrow": return KeyCode.LeftArrow;
            case "R Arrow": return KeyCode.RightArrow;
            case "1": return KeyCode.Alpha1;
            case "2": return KeyCode.Alpha2;
            case "3": return KeyCode.Alpha3;
            case "4": return KeyCode.Alpha4;
            case "5": return KeyCode.Alpha5;
            case "6": return KeyCode.Alpha6;
            case "7": return KeyCode.Alpha7;
            case "8": return KeyCode.Alpha8;
            case "9": return KeyCode.Alpha9;
            case "0": return KeyCode.Alpha0;
            case "Tab": return KeyCode.Tab;
            default:
                return KeyCode.Mouse0;
        }
    }

    private void cycleDropReset(){
        int val = PlayerPrefs.GetInt("player.colorSwitching");
        switch (val){
            case 0: //cycle off, hotkeys on
                moveStats.SingleColorSwitch = false;
                moveStats.ScrollWheel = false;
                break;
            case 1: //cycle on, hotkeys off
                moveStats.SingleColorSwitch = true;
                moveStats.ScrollWheel = false;
                break;
            case 2: //cycle on, hotkeys off, scroll wheel
                moveStats.SingleColorSwitch = true;
                moveStats.ScrollWheel = true;
                break;
            default:
                moveStats.SingleColorSwitch = false;
                moveStats.ScrollWheel = false;
                break;
        }
    }

    public void controlSchemeReset(){
        int val = PlayerPrefs.GetInt("player.controlSchemes");
        switch (val){
            case 0: //Arrow keys
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.ArrowKeys;
                break;
            case 1: //WAD
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.WAD;
                break;
            default:
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.ArrowKeys;
                break;
        }
    }
}
