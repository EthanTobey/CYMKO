using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DisplayPopup : MonoBehaviour {

    [Tooltip("The DialoguePopup GameObject which includes the PopupText as its child")]
    [SerializeField] private GameObject _popup;

    [Tooltip("The delay (in seconds) before the popup disappears after leaving the trigger box")]
    [SerializeField] private float _delay = 2f;

    [Tooltip("For hub tutorial popups, defines whether the text changes based on levels completed")]
    [SerializeField] private bool _dynamicLevel = true;
    [Tooltip("Defines after which levels the popup will display (i.e. if index 2 is false, no popup will display after beating the second boss")]
    [SerializeField] private bool[] _levelsToDisplay;

    [Tooltip("An array of options, the text at each index will be displayed when the corresponding boss has been beaten"
        + "\nUse the notation of [KeybindName] to reference keybinds with the relevant name from ScriptableMoveStats")]
    [SerializeField] private string[] _textOptions;

    [Tooltip("For reading keybinds")]
    [SerializeField] private ScriptableMoveStats _playerStats;

    private TextMeshProUGUI _popupText;
    private string _curText;
    private bool _closing; //used to prevent the coroutine from closing if player reenters trigger after leaving before it closed -- technically not necessary, but just in case


    void Start() {
        _popupText = _popup.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        _popup.SetActive(false); //make sure it is inactive
        _closing = false;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(!_popup.activeSelf && _levelsToDisplay[StaticGameState.colorsUnlocked]) {
            fillKeyNames();
            _popup.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision) {
        if (_dynamicLevel && _levelsToDisplay[StaticGameState.colorsUnlocked])
            _popupText.text = _textOptions[StaticGameState.colorsUnlocked];
        else
            _popupText.text = _textOptions[0];
        _curText = _popupText.text;
        _closing = false;
    }

    private void OnTriggerExit2D(Collider2D collision) {
        _closing = true;
        StartCoroutine(ClosePopup());
    }

    private IEnumerator ClosePopup() {
        yield return new WaitForSeconds(_delay);
        if (_popup != null && _popup.activeSelf && _closing && _popupText.text == _curText) //checks that popup is active and using text from this trigger and not another
            _popup.SetActive(false);

    }

    private void fillKeyNames() {
        //will adapt the work from KeybindButton next submission
    }
}
