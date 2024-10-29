using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControlSchemeDrop : MonoBehaviour
{
    [SerializeField] private ScriptableMoveStats moveStats;
    private TMP_Dropdown dropdown;
    
    void Start(){
        dropdown = this.GetComponent<TMP_Dropdown>();
        dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    public void OnDropdownValueChanged(int val){
        switch (val){
            case 0: //WAD
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.WAD;
                break;
            case 1: //Arrow keys
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.ArrowKeys;
                break;
            default:
                moveStats.ControlScheme = ScriptableMoveStats.controlSchemes.ArrowKeys;
                break;
        }
        PlayerPrefs.SetInt("player.controlSchemes",val);
    }
}
