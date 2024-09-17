using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HUDScript : MonoBehaviour
{

    [SerializeField] private PlayerHealth PlayerState;
    private RectTransform healthBar;
    static float maxWidth;
    private float currentWidth;

    // Start is called before the first frame update
    void Start()
    {
        healthBar = this.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<RectTransform>();
        maxWidth = healthBar.sizeDelta.x;
    }

    // Update is called once per frame
    void Update()
    {
        currentWidth = maxWidth * ((float)PlayerState.getCurrentHealth() / (float)PlayerState.getMaxHealth());
        healthBar.sizeDelta = new Vector2(currentWidth, healthBar.sizeDelta.y);
    }
}
