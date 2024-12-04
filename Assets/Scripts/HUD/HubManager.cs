using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HubManager : MonoBehaviour {
    [SerializeField] GameObject[] _portals;

    void Start() {
        if (!StaticGameState.getBossRoomOpen(4)) //unless final boss is active
            for (int i=0; i<3; i++)
                _portals[i].gameObject.SetActive(i <= StaticGameState.colorsUnlocked); //activate appropriate portals
        else
            _portals[3].gameObject.SetActive(true); // the final boss portal
    }
}
