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

    private RectTransform healthBar;
    private float maxWidth; //Static breaks it when training dummies have different sized health bars
    private float currentWidth;

    // Start is called before the first frame update
    void Start() {
        healthBar = this.transform.GetChild(0).gameObject.GetComponent<RectTransform>();
        maxWidth = healthBar.GetComponent<RectTransform>().sizeDelta.x;
        healthBar.sizeDelta = new Vector2(maxWidth, healthBar.sizeDelta.y);
    }

    // Update is called once per frame
    public void UpdateHealth(int currentHealth, int maxHealth) {
        currentWidth = maxWidth * ((float)currentHealth / (float)maxHealth);
        healthBar.sizeDelta = new Vector2(currentWidth, healthBar.sizeDelta.y);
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
        healthBar.transform.GetComponent<Image>().sprite = colorSprite;
    }
}
