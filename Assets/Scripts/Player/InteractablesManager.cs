using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractablesManager : MonoBehaviour
{
    private PlayerHealth health;
    private int maxStamina;
    // Start is called before the first frame update
    void Start()
    {
        health = GetComponent<PlayerHealth>();
          maxStamina = health.getMaxStamina();
    }
private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("MedPack")) {
            Debug.Log("picked up healthpack");
            health.setCurrentHealth(maxStamina);
            Destroy(other.gameObject);
        }
        
    }

}
