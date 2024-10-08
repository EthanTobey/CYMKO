using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;
using TMPro;

public class KeybindButton : MonoBehaviour
{
    [SerializeField] private ScriptableMoveStats moveStats;
    private TextMeshProUGUI keyText;
    
    void Start(){
        keyText = this.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
    }

    public void changeKeyBinding(string stat){
        StartCoroutine(waitforkey(stat));
        //Input.GetKey()
    }

    IEnumerator waitforkey(string stat){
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
            default:
                return keyString;
        }
    }

    private bool validateKey(KeyCode pressedkey){
        return !(pressedkey == KeyCode.Return && 
            pressedkey == KeyCode.Tab &&
            pressedkey == KeyCode.Backspace &&
            pressedkey == KeyCode.Delete &&
            pressedkey == KeyCode.CapsLock &&
            pressedkey == KeyCode.Insert &&
            pressedkey == KeyCode.LeftControl &&
            pressedkey == KeyCode.RightControl &&
            pressedkey == KeyCode.LeftAlt &&
            pressedkey == KeyCode.RightAlt);
    }
}
