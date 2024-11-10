using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HubManager : MonoBehaviour {
    [SerializeField] GameObject[] _portals;

    void Start() {
        if (StaticGameState.colorsUnlocked < 3)
            for (int i=0; i<StaticGameState.colorsUnlocked+1; i++) {
                _portals[i].gameObject.SetActive(true);
            }
        else {
            for (int i=0; i<3; i++)
                _portals[i].gameObject.SetActive(false);
            // Could spawn boss to the room here to run some dialogue before revealing final portals or something
            //_portals[4].gameObject.SetActive(true); // the end-game portal -- uncomment this once added to scene
        }
    }
}
