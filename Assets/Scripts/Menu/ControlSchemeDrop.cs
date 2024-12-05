using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControlSchemeDrop : MonoBehaviour
{
    [SerializeField] private ScriptableMoveStats moveStats;
    private PlayerController playerController;
    private TMP_Dropdown dropdown;
    
    void Start(){
        dropdown = this.GetComponent<TMP_Dropdown>();
        dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        GameObject player = GameObject.Find("Player");
        if(player != null)
            playerController = GameObject.Find("Player").GetComponent<PlayerController>();

        dropdown.value = (int)moveStats.ControlScheme; //the initial playerprefs read done via main menu
    }

    public void OnDropdownValueChanged(int val) {
        switch (val){
            case 0: //Arrow keys
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.ArrowKeys;
                break;
            case 1: //WASD
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.WASD;
                break;
            default:
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.ArrowKeys;
                break;
        }
        PlayerPrefs.SetInt("player.controlSchemes",val);
        if(playerController != null)
            playerController.SwitchControls();
    }
}
