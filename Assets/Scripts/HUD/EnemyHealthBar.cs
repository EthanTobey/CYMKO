using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthBar : MonoBehaviour {

    private RectTransform healthBar;
    private float maxWidth;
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
}
