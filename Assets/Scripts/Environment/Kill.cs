using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kill : MonoBehaviour
{
    public GameObject Player;
    // Start is called before the first frame update

    void Update(){
       
        if(Player.transform.position.y <= gameObject.transform.position.y + 2){
            if(Player.transform.position.y >= gameObject.transform.position.y - 2){
                if(Player.transform.position.x >= gameObject.transform.position.x - 2){
                    if(Player.transform.position.x <= gameObject.transform.position.x + 2){
                        Player.GetComponent<PlayerHealth>().Die();
                    }
            }
        }
        }

    
    }
}
