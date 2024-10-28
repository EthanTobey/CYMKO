using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{

    [SerializeField] Sprite cyan;
    [SerializeField] Sprite yellow;
    [SerializeField] Sprite magenta;
    [SerializeField] Sprite gray;
    private Image bar;
    private GameObject healthBar1;
    private GameObject healthBar2;
    private GameObject healthBar3;
    private float maxWidth; //Static breaks it when training dummies have different sized health bars
    private float currentWidth;

    // Start is called before the first frame update
    void Start() {
        healthBar1 = this.transform.GetChild(0).gameObject;
        healthBar2 = this.transform.GetChild(1).gameObject;
        healthBar3 = this.transform.GetChild(2).gameObject;
    }

    // Update is called once per frame
    public void UpdateHealth(int currentHealth, int maxHealth) {
        switch (currentHealth){
            case 3:
                healthBar1.SetActive(true);
                healthBar2.SetActive(true);
                healthBar3.SetActive(true);
                break;
            case 2:
                healthBar1.SetActive(true);
                healthBar2.SetActive(true);
                healthBar3.SetActive(false);
                break;
            case 1:
                healthBar1.SetActive(true);
                healthBar2.SetActive(false);
                healthBar3.SetActive(false);
                break;
            case 0:
                healthBar1.SetActive(false);
                healthBar2.SetActive(false);
                healthBar3.SetActive(false);
                break;
            default:
                healthBar1.SetActive(true);
                healthBar2.SetActive(true);
                healthBar3.SetActive(true);
                break;
        }
    }

    public void UpdateColor(ColorStates color){
        switch(color){
            case ColorStates.cyan:
                manualColorSwitching(cyan);
                break;
            case ColorStates.yellow:
                manualColorSwitching(yellow);
                break;
            case ColorStates.magenta:
                manualColorSwitching(magenta);
                break;
            default:
                manualColorSwitching(gray);
                break;
        }
    }

    private void manualColorSwitching(Sprite colorSprite){
        healthBar1.GetComponent<Image>().sprite = colorSprite;
        healthBar2.GetComponent<Image>().sprite = colorSprite;
        healthBar3.GetComponent<Image>().sprite = colorSprite;
    }
}
