using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class HubCamController : SwitchToFollowCam {
    private Transform _worldCam; // the parent object housing all the cameras -- the easiest part to rotate
    [Tooltip("The total delay the very first time the cutscene plays")]
    [SerializeField] private float firstDelay = 4f;
    [Tooltip("The total delay after the hub has been updated after bosses")]
    [SerializeField] private float repeatDelay = 2.8f;

    protected override void Start() {
        int level = 1; //the build index for the hub scene
        _pC = GameObject.Find("Player").GetComponent<PlayerController>();
        _pC._isDashing = true; // a somewhat haphazard way of disabling player movement during cutscene

        _worldCam = transform.parent;

        if (StaticGameState.cutscenesPlayed[level]) {
            if (StaticGameState.hubUpdated) { //if cutscene has played, but also something new in hub, play without the poster bit
                StaticGameState.hubUpdated = false;
                StartCoroutine(LingerOnPoster(repeatDelay));
            } else { // end cutscene if it has already played and nothing new in hub
                _worldCam.eulerAngles = Vector3.zero;
                EndCutscene();
            }
        } else {
            StaticGameState.cutscenesPlayed[level] = true;
            StartCoroutine(LingerOnPoster(firstDelay));
        }
    }

    protected override void Update() {
        if (_cart.m_Position == _cart.m_Path.MaxPos) //when camera reaches the end of its path
            EndCutscene();
    }

    private IEnumerator LingerOnPoster(float delay) {
        float baseRotation = _worldCam.eulerAngles.x;
        float speed = _cart.m_Speed;
        _cart.m_Speed = 0;
        yield return new WaitForSeconds(delay/2);
        while (_worldCam.eulerAngles.x != 0) {
            _worldCam.eulerAngles = Vector2.MoveTowards((Vector2)_worldCam.eulerAngles, Vector2.zero, baseRotation * Time.deltaTime*2/delay); //rotates to 2D over the same time as delay 
            yield return null;
        }
        _cart.m_Speed = speed;
    }
}
