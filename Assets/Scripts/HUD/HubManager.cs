using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HubManager : MonoBehaviour {
    [SerializeField] GameObject[] _portals;

    void Start() {
        for (int i=0; i<StaticGameState.colorsUnlocked+1; i++) {
            if (i < 3) //StaticGameState.colorUnlocked goes up to 4, we could add a fourth end-game portal for this
                _portals[i].gameObject.SetActive(true);
        }
    }
}
