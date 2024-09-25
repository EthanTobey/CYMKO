using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* This class detects input changes in the player and passes them along
   to the various other scripts in the prefab. */
public class HUDScript : MonoBehaviour
{

    [SerializeField] private GameObject player;
    private PlayerHealth playerHealth;
    private ColorState playerColor;

    private HealthBar healthbar;
    private ColorIndicator colorbar;

    // Start is called before the first frame update
    void Start()
    {
        this.playerHealth = this.player.GetComponent<PlayerHealth>();
        this.playerColor = this.player.GetComponent<ColorState>();
        
        this.healthbar = this.transform.GetChild(0).gameObject.GetComponent<HealthBar>();
        this.colorbar = this.transform.GetChild(1).gameObject.GetComponent<ColorIndicator>();
    }

    // Update is called once per frame
    void Update()
    {
        //update health
        healthbar.UpdateHealth(playerHealth.getCurrentHealth(), playerHealth.getMaxHealth());
        //update color
        colorbar.UpdateColor(playerColor.getCurrentColor());
    }
}
