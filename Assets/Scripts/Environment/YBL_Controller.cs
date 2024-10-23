using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowBossController : MonoBehaviour
{
    public GameObject Player;
    public GameObject YellowBoss;
    public GameObject HubPortal;

    [SerializeField] private WorldManager WorldManager;

    
    // Start is called before the first frame update
    void Start() {
       
        Player.transform.position = new Vector3(-10, -3, 0);
        HubPortal.SetActive(false);
        StaticGameState.setBossRoomUnlocked(6);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(YellowBoss == null){
            HubPortal.SetActive(true);
            WorldManager.beatLevel(2);
            Player.GetComponent<PlayerColor>().colorsUnlocked = 2;
            
        }
        
        
    }
}
