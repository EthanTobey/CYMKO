using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractablesManager : MonoBehaviour {

    private PlayerHealth health;

    // Start is called before the first frame update
    void Start() {
        health = GetComponent<PlayerHealth>();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag("MedPack") && health.getCurrentHealth() != health.getMaxHealth()) { //only picks up medpacks when under max health
            Debug.Log("picked up healthpack");
            health.setCurrentHealth(health.getCurrentHealth() + 2);
            Debug.Log("health is now" + health.getCurrentHealth());
            Destroy(other.gameObject);
        }
    }
}
