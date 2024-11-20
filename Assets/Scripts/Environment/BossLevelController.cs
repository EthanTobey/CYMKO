using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossLevelController : MonoBehaviour {

    [Tooltip("The number of the boss, starting from 1 for cyan and reaching 4 for the final boss")]
    [SerializeField] private int _bossNumber;
    [SerializeField] private GameObject _boss;
    [SerializeField] private GameObject _hubPortal;

    private WorldManager _worldManager;

    // Start is called before the first frame update
    void Start() {
        _worldManager = GetComponent<WorldManager>();
        StaticGameState.setBossRoomUnlocked(_bossNumber);
        _hubPortal.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        if(_boss == null) {
            _hubPortal.SetActive(true);
            _worldManager.beatLevel(_bossNumber);
            if (_bossNumber == 3)
                StaticGameState.setBossRoomUnlocked(4);
            if (_bossNumber == 4)
                SceneManager.LoadScene("GameFinished");
        }
    }
}
