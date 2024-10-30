using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalBossLevelController : MonoBehaviour {

    [SerializeField] private GameObject _finalBoss;
    [SerializeField] private GameObject _hubPortal;

    private WorldManager _worldManager;

    // Start is called before the first frame update
    void Start() {
        _worldManager = GetComponent<WorldManager>();
        _hubPortal.SetActive(false);
        StaticGameState.setBossRoomUnlocked(8);
    }

    // Update is called once per frame
    void Update() {
        if (_finalBoss == null) {
            _hubPortal.SetActive(true);
            _worldManager.beatLevel(4);
        }
    }
}
