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

    private HealthBar healthbar;
    private Image colorbar; //using this for a janky implementation of heart on hud for now
    private StaminaBar staminaBar;

    // Start is called before the first frame update
    void Start()
    {
        this.playerHealth = this.player.GetComponent<PlayerHealth>();
        this.playerColor = this.player.GetComponent<PlayerColor>();
        
        this.healthbar = this.transform.GetChild(0).gameObject.GetComponent<HealthBar>();
        this.staminaBar = this.transform.GetChild(1).gameObject.GetComponent<StaminaBar>();
        this.colorbar = this.transform.GetChild(3).GetChild(0).gameObject.GetComponent<Image>();
        
    }

    // Update is called once per frame
    void Update()
    {
        //update health
        healthbar.UpdateHealth(playerHealth.getCurrentHealth(), playerHealth.getMaxHealth());
        //update color & stamina
        staminaBar.UpdateColor(playerColor.getColor());
        staminaBar.UpdateStamina(playerHealth.getStamina(), playerHealth.getMaxStamina());
        UpdateHeartColor();
    }

    private void UpdateHeartColor()
    {
        switch (playerColor.getColor()) {
            case ColorStates.cyan: colorbar.color = Color.cyan; break;
            case ColorStates.yellow: colorbar.color = Color.yellow; break;
            case ColorStates.magenta: colorbar.color = Color.magenta; break;
            default: colorbar.color = Color.white; break;
        }
    }
}
