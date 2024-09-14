using System.Collections;
using System.Collections.Generic;
using TarodevController;
using UnityEngine;

public class ColorState : MonoBehaviour {
    public int colorsUnlocked;
    private int color;
    //this will have access to the sprites and animator as needed
    void Start() {
        colorsUnlocked = 0;
    }

    public void colorShift(int numColor) {
        if (numColor <= colorsUnlocked) {
            color = numColor;
            //update sprite
        }
    }

    public void attack() {
        
    }
}
