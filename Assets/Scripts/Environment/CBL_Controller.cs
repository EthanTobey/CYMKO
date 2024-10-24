using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CBL_Controller : MonoBehaviour
{

    public GameObject Player;
    public GameObject CyanBoss;
    public GameObject HubPortal;


    [SerializeField] private WorldManager WorldManager;



    // Start is called before the first frame update
    void Start()
    {
        StaticGameState.setBossRoomUnlocked(5);
        StaticGameState.inBossFight = false;
        Player.transform.position = new Vector3(-10.3f, 23.5f, 0);
        HubPortal.SetActive(false);
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if(CyanBoss == null && StaticGameState.inBossFight){
            HubPortal.SetActive(true);
            WorldManager.beatLevel(1);
            Player.GetComponent<PlayerColor>().colorsUnlocked = 1;
            
        }
        
    }
}
