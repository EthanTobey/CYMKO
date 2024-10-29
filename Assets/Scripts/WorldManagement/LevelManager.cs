using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour {
    [Tooltip("Where the player starts the level")]
    [SerializeField] private Vector2 _playerStart;
    private GameObject _player;

    void Start() {
        _player = GameObject.Find("Player");
       _player.transform.position = _playerStart;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        AbstractHealth triggerHealth = other.GetComponent<AbstractHealth>();
        if (triggerHealth != null)
            triggerHealth.Die();
    }
}
