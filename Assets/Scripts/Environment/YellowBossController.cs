using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowBossController : MonoBehaviour
{
    public GameObject Player;
    public GameObject YellowBoss;
    public GameObject HubPortal;
    
    // Start is called before the first frame update
    void Start() {
       
        Player.transform.position = new Vector3(-10, -3, 0);
        HubPortal.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.transform.position.y <= -50){
            Player.GetComponent<PlayerHealth>().Die();
        }

        if(YellowBoss == null){
            HubPortal.SetActive(true);
        }

        
        
    }
}
