using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class DisplayPopup : MonoBehaviour {

    [Tooltip("The DialoguePopup GameObject which includes the PopupText as its child")]
    [SerializeField] private GameObject _popup;

    [Tooltip("The delay (in seconds) before the popup disappears after leaving the trigger box")]
    [SerializeField] private float _delay = 2f;

    [Tooltip("For hub tutorial popups, defines whether the text changes based on levels completed \n NOTE: Requires a unique text option for each enabled level to display")]
    [SerializeField] private bool _dynamicLevel = true;
    [Tooltip("Defines after which levels the popup will display (i.e. if index 2 is false, no popup will display after beating the second boss")]
    [SerializeField] private bool[] _levelsToDisplay;

    [Tooltip("An array of options, the text at each index will be displayed when the corresponding boss has been beaten"
        + "\nUse the notation of [KeybindName] to reference keybinds with the relevant name from ScriptableMoveStats")]
    [SerializeField] [TextArea] private string[] _textOptions;

    [Tooltip("For reading keybinds")]
    [SerializeField] private ScriptableMoveStats _playerStats;

    private TextMeshProUGUI _popupText;
    private string _curText;
    private bool _closing; //used to prevent the coroutine from closing if player reenters trigger after leaving before it closed -- technically not necessary, but just in case
    private int[] _displayedLevels; //a trimmed list of indecies to read from _textOptions using _levelsToDisplay without needing empty strings for unused levels


    void Start() {
        if (_levelsToDisplay[StaticGameState.colorsUnlocked]) {
            _popupText = _popup.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            _popup.SetActive(false); //make sure it is inactive
            _closing = false;
            _displayedLevels = new int[_levelsToDisplay.Length];
            int b = 0;
            for (int i=0; i < _levelsToDisplay.Length; i++) {
                if (_levelsToDisplay[i]) {
                    _displayedLevels[i] = b;
                    b++;
                }
            }
            if (_dynamicLevel && _textOptions.Length < b)
                Debug.LogWarning("When Dynamic Level is enabled, there must be a unique text option for each level enabled in Levels to Display. Too few text options will likely cause errors" +
                    "\n Check " + gameObject.name + " to ensure there are enough text options");
        } else
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        _closing = false;
        if (_levelsToDisplay[StaticGameState.colorsUnlocked]) {
            int index = 0;
            if (_dynamicLevel)
                index = _displayedLevels[StaticGameState.colorsUnlocked];
            fillKeyNames(index);
            _popupText.text = _curText;
            _popup.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if(_popup != null && gameObject.activeSelf) {
            StartCoroutine(ClosePopup());
            _closing = true;
        }
    }

    private IEnumerator ClosePopup() {
        yield return new WaitForSeconds(_delay);
        if (_popup != null && _popup.activeSelf && _closing && _popupText.text == _curText) //checks that popup is active and using text from this trigger and not another
            _popup.SetActive(false);
    }

    private void fillKeyNames(int index) {
        bool filling = false;
        int bindingStart = 0;
        int bindingLength = 0;
        _curText = _textOptions[index];
        for (int j=0; j < _curText.Length; j++) {
            if (_curText[j] == '[') {
                filling = true;
                bindingStart = j + 1;
            } else if (filling && _curText[j] == ']') {
                filling = false;
                bindingLength = j - bindingStart;
                string binding = _curText.Substring(bindingStart, bindingLength);
                if(_playerStats.GetType().GetField(binding) != null) {
                    KeyCode keyCode = (KeyCode)_playerStats.GetType().GetField(binding).GetValue(_playerStats);
                    _curText = _curText.Replace('[' + binding + ']', checkForSpecialKeys(keyCode, keyCode.ToString()).ToUpper());
                    j = bindingStart; //may create some extra work for longer keys, but for most single letter keys will pick up in proper place
                    //technically even skips the next character still, but that should be a space anyway
                }
            }
        }
    }

    private string checkForSpecialKeys(KeyCode keyCode, String keyString) {
        switch (keyCode) {
            case KeyCode.Mouse0:
                return "Left Click";
            case KeyCode.Mouse1:
                return "Right Click";
            case KeyCode.Mouse2:
                return "Middle Mouse Button";
            case KeyCode.Space:
                return "Space";
            case KeyCode.UpArrow:
                return "Up Arrow";
            case KeyCode.DownArrow:
                return "Down Arrow";
            case KeyCode.LeftArrow:
                return "Left Arrow";
            case KeyCode.RightArrow:
                return "Right Arrow";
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
}
