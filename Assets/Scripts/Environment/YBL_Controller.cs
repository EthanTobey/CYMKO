using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowBossController : MonoBehaviour {

    [SerializeField] private GameObject _yellowBoss;
    [SerializeField] private GameObject _hubPortal;

    private WorldManager _worldManager;

    // Start is called before the first frame update
    void Start() {
        _worldManager = GetComponent<WorldManager>();
        _hubPortal.SetActive(false);
        StaticGameState.setBossRoomUnlocked(6);
    }

    // Update is called once per frame
    void Update() {
        if(_yellowBoss == null){
            _hubPortal.SetActive(true);
            _worldManager.beatLevel(2);        }
    }
}
