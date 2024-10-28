using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.SceneManagement;

public class SwitchToFollowCam : MonoBehaviour {

    [SerializeField] private CinemachineDollyCart cart;

    void Start () {
        int level = SceneManager.GetActiveScene().buildIndex;
        if (StaticGameState.cutscenesPlayed[level]) // true if the camera pan has already been played before
            gameObject.SetActive(false);
        else
            StaticGameState.cutscenesPlayed[level] = true;
    }

    // Update is called once per frame
    void Update() {
        if (cart.m_Position == cart.m_Path.PathLength) { //when camera reaches the end of its path
            gameObject.SetActive(false);
        }
    }
}