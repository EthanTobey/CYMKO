using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CBL_Controller : MonoBehaviour {

    [SerializeField] private GameObject _cyanBoss;
    [SerializeField] private GameObject _hubPortal;

    private WorldManager _worldManager;

    // Start is called before the first frame update
    void Start() {
        _worldManager = GetComponent<WorldManager>();
        StaticGameState.setBossRoomUnlocked(5);
        StaticGameState.inBossFight = false;
        _hubPortal.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        if(_cyanBoss == null && StaticGameState.inBossFight == false){
            _hubPortal.SetActive(true);
            _worldManager.beatLevel(1);
        }
    }
}
