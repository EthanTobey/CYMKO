using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class StaminaBar : MonoBehaviour
{
    private RectTransform staminaBar;
    [SerializeField] private Image staminaColor;
    static float maxWidth;
    private float currentWidth;

    // Start is called before the first frame update
    void Start()
    {
        staminaBar = this.transform.GetChild(0).gameObject.GetComponent<RectTransform>();
        staminaColor = this.transform.GetChild(0).GetComponent<Image>();
        maxWidth = staminaBar.sizeDelta.x;
    }

    // Update is called once per frame
    public void UpdateStamina(int currentStam, int maxStam)
    {
        currentWidth = maxWidth * ((float)currentStam / (float)maxStam);
        staminaBar.sizeDelta = new Vector2(currentWidth, staminaBar.sizeDelta.y);
    }

    // Update is called once per frame
    public void UpdateColor(ColorStates color) {
        switch(color){
            case ColorStates.cyan:
                staminaColor.color = new Color(0, 255, 255);
                break;
            case ColorStates.yellow:
                staminaColor.color = new Color(255, 255, 0);
                break;
            case ColorStates.magenta:
                staminaColor.color = new Color(255, 0, 255);
                break;
            default:
                staminaColor.color = new Color(255, 255, 255); //base in cymk is white
                break;
        }
    }
}
