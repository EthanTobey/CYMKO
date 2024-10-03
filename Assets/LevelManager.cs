using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject Player;
    public GameObject CyanBoss;
    public GameObject VictoryChamber;
    public GameObject BossDoor;
    public GameObject portal;
    public GameObject arrow;

    // Start is called before the first frame update
    void Start()
    {
        VictoryChamber.SetActive(false);
        //Player.transform.position = new Vector3(1, 0, 0);
        portal.SetActive(false);
        arrow.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.transform.position.y < -10){
            Player.GetComponent<PlayerHealth>().Die();
        
        }

        if(CyanBoss == null){
            
            BossDoor.SetActive(false);
            VictoryChamber.SetActive(true);
            portal.SetActive(true);
            arrow.SetActive(true);

        }
        
    }
}
