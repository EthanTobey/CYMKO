using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;
using TMPro;

public class KeybindButton : MonoBehaviour
{
    [SerializeField] private ScriptableMoveStats moveStats;
    [SerializeField] private string stat;
    private TextMeshProUGUI keyText;
    
    void Start() {
        keyText = this.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
        KeyCode keyCode = (KeyCode)moveStats.GetType().GetField(stat).GetValue(moveStats);
        keyText.text = checkForSpecialKeys(keyCode, keyCode.ToString()).ToUpper();
    }

    public void changeKeyBinding(){
        StartCoroutine(waitforkey());
        //Input.GetKey()
    }

    IEnumerator waitforkey(){
        while(!Input.anyKeyDown) {
            yield return null;
        }

        FieldInfo field = moveStats.GetType().GetField(stat, BindingFlags.Public | BindingFlags.Instance);
        KeyCode pressedkey = KeyCode.Return;
        string keyString = Input.inputString;

        // check for arrow keys
        foreach (KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode))) {
            if (Input.GetKeyDown(keyCode)){
                pressedkey = keyCode;
                Debug.Log("Key Pressed: " + keyCode); // Logs the KeyCode
                break; // Exit the loop once we find the pressed key
            }
        }

        if (pressedkey == KeyCode.Return){
            Debug.LogWarning("No KeyCode found.");
        } 
        else if (!validateKey(pressedkey)) {
            Debug.LogWarning("Not a valid KeyCode.");
        }
        else {
            field.SetValue(moveStats, pressedkey);
            keyString = checkForSpecialKeys(pressedkey, keyString);
            keyText.text = keyString.ToUpper();
        }
        PlayerPrefs.SetString(stat,keyString);
    } 

    private string checkForSpecialKeys(KeyCode pressedkey, String keyString){
        switch (pressedkey){
            case KeyCode.Mouse0:
                return "L Mouse";
            case KeyCode.Mouse1:
                return "R Mouse";
            case KeyCode.Mouse2:
                return "Mid Mouse";
            case KeyCode.Space:
                return "Space";
            case KeyCode.UpArrow:
                return "U Arrow";
            case KeyCode.DownArrow:
                return "D Arrow";
            case KeyCode.LeftArrow:
                return "L Arrow";
            case KeyCode.RightArrow:
                return "R Arrow";
            case KeyCode.Alpha1:
                return "1";
            case KeyCode.Alpha2:
                return "2";
            case KeyCode.Alpha3:
                return "3";
            case KeyCode.Alpha4:
                return "4";
            case KeyCode.Alpha5:
                return "5";
            case KeyCode.Alpha6:
                return "6";
            case KeyCode.Alpha7:
                return "7";
            case KeyCode.Alpha8:
                return "8";
            case KeyCode.Alpha9:
                return "9";
            case KeyCode.Alpha0:
                return "0";
            case KeyCode.Tab:
                return "Tab";
            default:
                return keyString;
        }
    }

    private bool validateKey(KeyCode pressedkey){
        return !(pressedkey == KeyCode.Return ||
            pressedkey == KeyCode.Backspace ||
            pressedkey == KeyCode.Delete ||
            pressedkey == KeyCode.CapsLock ||
            pressedkey == KeyCode.Insert ||
            pressedkey == KeyCode.LeftControl ||
            pressedkey == KeyCode.RightControl ||
            pressedkey == KeyCode.LeftAlt ||
            pressedkey == KeyCode.RightAlt);
    }
}
