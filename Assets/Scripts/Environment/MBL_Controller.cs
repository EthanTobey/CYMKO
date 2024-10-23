using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MBL_Controller : MonoBehaviour
{

    public GameObject Player;
    public GameObject HubPortal;
    public GameObject MagentaBoss;
    [SerializeField] private WorldManager WorldManager;
    // Start is called before the first frame update
    void Start()
    {
        StaticGameState.setBossRoomUnlocked(7);
        Player.transform.position = new Vector3(-10, -3, 0);
        HubPortal.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(MagentaBoss == null){
            HubPortal.SetActive(true);
            WorldManager.beatLevel(3);
            Player.GetComponent<PlayerColor>().colorsUnlocked = 3;
            
        }
        
    }
}
