using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossPlatformController : MonoBehaviour
{
     public Transform pointA; // oscillates between point A and B, assign in inspector
    public Transform pointB;
    public float speed = 2f; // platform movement speed
    public float waitTime = .2f; // waits a certain amt of time at each point




    public GameObject Player;
    public GameObject CyanBoss;
    public GameObject bossPlatBar;


    private bool triggeredCoroutine = false;

    void Start(){
        CyanBoss.SetActive(false);
        bossPlatBar.SetActive(false);
        

    }
 


    void Update(){
        if(triggeredCoroutine == false){
            if(Player.transform.position.y <= gameObject.transform.position.y + 2){
            if(Player.transform.position.x >= gameObject.transform.position.x - 2){
                if(Player.transform.position.x <= gameObject.transform.position.x + 2){
                    StartCoroutine(MovePlatform());
                    triggeredCoroutine = true;
                }
            }
        }

        }

      
        

    }

    private IEnumerator MovePlatform()
    {
        bossPlatBar.SetActive(true);
        while (true)
        {
            while (Vector3.Distance(transform.position, pointB.position) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, pointB.position, speed * Time.deltaTime);
                yield return null; 
            }

            

            CyanBoss.SetActive(true);
            //StaticGameState.inBossFight = true;
            gameObject.SetActive(false);
            
            yield return new WaitForSeconds(waitTime);
            
            

            
            

        }
    }

    

}
