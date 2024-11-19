using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Boss4Color : AbstractColorState {
    Boss4Controller _bossController;
    [SerializeField] private ColorStates bossColor;
    private SpriteRenderer[] _sprites;

    protected void Start() {
        _bossController = GetComponent<Boss4Controller>();
        currentColor = bossColor;
        _sprites = GetComponentsInChildren<SpriteRenderer>();
    }
    
    public override void colorShift(ColorStates newColor) {
        base.colorShift(newColor); //sets currentColor to newColor
        //color switching animation if desired
    }
}
