using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.SceneManagement;

public class SwitchToFollowCam : MonoBehaviour {

    [SerializeField] protected CinemachineDollyCart _cart;
    protected PlayerController _pC;
    private AbstractBossController _boss;
    private Boss3Controller thirdBoss = null; //because it's all special like with editing Animating directly

    protected virtual void Start () {
        int level = SceneManager.GetActiveScene().buildIndex;
        _pC = GameObject.Find("Player").GetComponent<PlayerController>();
        _pC._isDashing = true; // a somewhat haphazard way of disabling player movement during cutscene

        if (level > 4 && level < 9) { //if this is a boss level, find the boss and disable it's movement too
            _boss = FindAnyObjectByType<AbstractBossController>();
            if (_boss)
                if(_boss.TryGetComponent<Boss3Controller>(out thirdBoss))
                    thirdBoss.Animating = true;
                else
                    _boss.Charging = true; //same logic as for player, disabling movement/attacks -- still equally questionable but functional
        }

        if (StaticGameState.cutscenesPlayed[level]) // true if the camera pan has already been played before
            EndCutscene();
        else
            StaticGameState.cutscenesPlayed[level] = true;
    }

    // Update is called once per frame
    protected void Update() {
        if (_cart.m_Position == _cart.m_Path.PathLength) //when camera reaches the end of its path
            EndCutscene();
        else if (Input.GetKeyDown(KeyCode.Tab))
            EndCutscene();
    }

    protected virtual void EndCutscene() {
        _pC._isDashing = false;
        if (_boss)
            if (_boss.TryGetComponent<Boss3Controller>(out thirdBoss))
                thirdBoss.Animating = false;
            else
                _boss.Charging = false; //same logic as for player, disabling movement/attacks -- still equally questionable but functional
        gameObject.SetActive(false);
    }
}