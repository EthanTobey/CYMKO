using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaminaBar : MonoBehaviour
{
    private RectTransform staminaBar;
    static float maxWidth;
    private float currentWidth;

    // Start is called before the first frame update
    void Start()
    {
        staminaBar = this.transform.GetChild(0).gameObject.GetComponent<RectTransform>();
        maxWidth = staminaBar.sizeDelta.x;
    }

    // Update is called once per frame
    public void UpdateStamina(int currentStam, int maxStam)
    {
        currentWidth = maxWidth * ((float)currentStam / (float)maxStam);
        staminaBar.sizeDelta = new Vector2(currentWidth, staminaBar.sizeDelta.y);
    }
}
