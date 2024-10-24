using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject Player;
    

    void Start() {
       
       Player.transform.position = new Vector3(1, 0, 0);
    
    }


    private void OnTriggerEnter2D(Collider2D other) {
        AbstractHealth triggerHealth = other.GetComponent<AbstractHealth>();
        if (triggerHealth != null)
            triggerHealth.Die();
    }
}
