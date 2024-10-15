using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelTwoManager : MonoBehaviour
{
    public GameObject Player;


    // Start is called before the first frame update
    void Start() {
            Player.transform.position = new Vector3(-5.7f, -3.37f, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.transform.position.y <= -50){
            Player.GetComponent<PlayerHealth>().Die();
        }
        
    }
}
