using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MBL_Controller : MonoBehaviour {

    [SerializeField] private GameObject _magentaBoss;
    [SerializeField] private GameObject _hubPortal;

    private WorldManager _worldManager;

    // Start is called before the first frame update
    void Start() {
        _worldManager = GetComponent<WorldManager>();
        StaticGameState.setBossRoomUnlocked(7);
        _hubPortal.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        if(_magentaBoss == null) {
            StaticGameState.setBossRoomUnlocked(8);
            _hubPortal.SetActive(true);
            _worldManager.beatLevel(3);
        }
    }
}
