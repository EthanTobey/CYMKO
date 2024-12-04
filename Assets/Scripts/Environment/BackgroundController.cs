using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundController : MonoBehaviour {
    private CinemachineBrain _camBrain;
    private float _baseY;
    private float _verticalDamping = 1.3f; // at 1, background does not move vertically relative to the camera -- the larger the number, the more it moves
    private ICinemachineCamera _cam;

    [SerializeField] private int _level;
    [SerializeField] private Sprite[] _backgrounds;

    void Start() {
        _camBrain = GameObject.Find("Main Camera").GetComponent<CinemachineBrain>();
        _cam = _camBrain.ActiveVirtualCamera;
        _baseY = transform.position.y - _camBrain.transform.position.y / _verticalDamping;
        _level = StaticGameState.colorsUnlocked - _level; //adjusts to index 0 for the first time backgrounds need to update and increments accordingly
        if ( _backgrounds != null && _backgrounds.Length >= _level+1 && _level >= 0) {
            foreach (SpriteRenderer s in GetComponentsInChildren<SpriteRenderer>())
                if(!s.name.Contains("Sun")) //just for level three sun to move with bg but not get replaced
                    s.sprite = _backgrounds[_level];
        }
    }

    // Update is called once per frame
    void LateUpdate() {
        if (_cam != _camBrain.ActiveVirtualCamera) {
            _cam = _camBrain.ActiveVirtualCamera;
            transform.position = new Vector3(transform.position.x, _baseY + _camBrain.transform.position.y / _verticalDamping, transform.position.z); //moves at start if respawning
            _baseY = transform.position.y - _camBrain.transform.position.y / _verticalDamping;
        }
        else
            transform.position = new Vector3(transform.position.x, _baseY + _camBrain.transform.position.y/_verticalDamping, transform.position.z);
    }
}
