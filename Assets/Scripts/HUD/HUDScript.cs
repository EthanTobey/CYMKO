using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/* This class detects input changes in the player and passes them along
   to the various other scripts in the prefab. */
public class HUDScript : MonoBehaviour
{

    [SerializeField] private GameObject player;
    private PlayerHealth playerHealth;
    private PlayerColor playerColor;

    [SerializeField] private HealthBar healthbar;
    [SerializeField] private StaminaBar staminaBar;
    [SerializeField] private ColorIndicator colorBase;

    // Start is called before the first frame update
    void Start()
    {
        this.playerHealth = this.player.GetComponent<PlayerHealth>();
        this.playerColor = this.player.GetComponent<PlayerColor>();
        
        //this.healthbar = this.transform.GetChild(0).gameObject.GetComponent<HealthBar>();
        //this.staminaBar = this.transform.GetChild(1).gameObject.GetComponent<StaminaBar>();
        //this.colorBase = this.transform.GetChild(2).gameObject.GetComponent<ColorIndicator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        //update health
        healthbar.UpdateHealth(playerHealth.getCurrentHealth(), playerHealth.getMaxHealth());
        healthbar.UpdateColor(playerColor.getColor());
        //update color & stamina
        staminaBar.UpdateColor(playerColor.getColor());
        staminaBar.UpdateStamina(playerHealth.getStamina(), playerHealth.getMaxStamina());
        colorBase.UpdateColor(playerColor.getColor());
    }
}
