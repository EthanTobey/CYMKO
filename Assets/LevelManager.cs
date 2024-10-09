using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject Player;
    public GameObject CyanBoss;
    public GameObject VictoryChamber;
    public GameObject BossDoor;
    public GameObject arrow;

    public GameObject bottomGround;
    public GameObject midGround;
    [SerializeField] private WorldManager WorldManager;

    // Start is called before the first frame update
    void Start() {
        VictoryChamber.SetActive(false);
        Player.transform.position = new Vector3(1, 0, 0);
        arrow.SetActive(false);
    }

    // Update is called once per frame
    void Update() {
        if(CyanBoss == null){
            BossDoor.SetActive(false);
            bottomGround.SetActive(false);
            midGround.SetActive(false);
            VictoryChamber.SetActive(true);
            arrow.SetActive(true);
            WorldManager.beatLevel(1);
            Player.GetComponent<PlayerColor>().colorsUnlocked = 1;
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        AbstractHealth triggerHealth = other.GetComponent<AbstractHealth>();
        if (triggerHealth != null)
            triggerHealth.Die();
    }
}
