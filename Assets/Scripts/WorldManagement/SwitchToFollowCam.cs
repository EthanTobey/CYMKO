using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.SceneManagement;

public class SwitchToFollowCam : MonoBehaviour {

    [SerializeField] private CinemachineDollyCart _cart;
    private PlayerController _pC;

    void Start () {
        int level = SceneManager.GetActiveScene().buildIndex;
        _pC = GameObject.Find("Player").GetComponent<PlayerController>();
        _pC._isDashing = true; // a somewhat haphazard way of disabling player movement during cutscene
        if (StaticGameState.cutscenesPlayed[level]) // true if the camera pan has already been played before
            EndCutscene();
        else
            StaticGameState.cutscenesPlayed[level] = true;
    }

    // Update is called once per frame
    void Update() {
        if (_cart.m_Position == _cart.m_Path.PathLength) { //when camera reaches the end of its path
            EndCutscene();
        }
    }

    private void EndCutscene() { 
        _pC._isDashing = false;
        gameObject.SetActive(false);
    }
}