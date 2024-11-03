using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CycleDrop : MonoBehaviour
{
    [SerializeField] private ScriptableMoveStats moveStats;
    [SerializeField] private Button letterKey;
    [SerializeField] private Button cyanKey;
    [SerializeField] private Button yellowKey;
    [SerializeField] private Button whiteKey;
    [SerializeField] private Button magentaKey;
    private TMP_Dropdown dropdown;
    
    void Start(){
        dropdown = this.GetComponent<TMP_Dropdown>();
        cycleEnabledButtons(dropdown.value);
        dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    public void OnDropdownValueChanged(int val){
        cycleEnabledButtons(val);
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
        PlayerPrefs.SetInt("player.colorSwitching",val);
    }

    private void cycleEnabledButtons(int typeEnabled){
        switch (typeEnabled){
            case 0: //cycle off, hotkeys on
                cyanKey.interactable = true;
                yellowKey.interactable = true;
                magentaKey.interactable = true;
                whiteKey.interactable = true;
                letterKey.interactable = false;
                break;
            case 1: //cycle on, hotkeys off
                cyanKey.interactable = false;
                yellowKey.interactable = false;
                magentaKey.interactable = false;
                whiteKey.interactable = false;
                letterKey.interactable = true;
                break;
            case 2: //cycle on, hotkeys off, scroll wheel
                cyanKey.interactable = false;
                yellowKey.interactable = false;
                magentaKey.interactable = false;
                whiteKey.interactable = false;
                letterKey.interactable = false;
                break;
            default: //cycle on, hotkeys off, scroll wheel
                cyanKey.interactable = false;
                yellowKey.interactable = false;
                magentaKey.interactable = false;
                whiteKey.interactable = false;
                letterKey.interactable = false;
                break;
        }
        /* I want to point out this could be done with:
            cyanKey.interactable = !moveStats.SingleColorSwitch;
            yellow.interactable = !moveStats.SingleColorSwitch;
            magenta.interactable = !moveStats.SingleColorSwitch;
            letterKey.interactable = !moveStats.ScrollWheel;
        // but I guess this would be less readable? So I relegate it to a comment :)
         */
         // yeah it was mostly for readability
    }
}
