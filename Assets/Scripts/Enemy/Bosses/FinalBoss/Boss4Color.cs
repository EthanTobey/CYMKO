using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss4Color : BossColor {
    Boss4Controller _bossController;
    private Color _displayColor;

    protected override void Start() {
        base.Start();
        _bossController = GetComponent<Boss4Controller>();
        switch (currentColor) {
            case ColorStates.cyan:
                _displayColor = Color.cyan;
                break;
            case ColorStates.yellow:
                _displayColor = Color.yellow;
                break;
            case ColorStates.magenta:
                _displayColor = Color.magenta;
                break;
            default:
                _displayColor = Color.white;
                break;
        }
        sprite.color = _displayColor;
        _bossController.VisibleColor = _displayColor;
    }
    
    public override void colorShift(ColorStates newColor) {
        base.colorShift(newColor); //sets currentColor to newColor

        switch(currentColor) {
            case ColorStates.cyan:
                _displayColor = Color.cyan;
                break;
            case ColorStates.yellow:
                _displayColor = Color.yellow;
                break;
            case ColorStates.magenta:
                _displayColor = Color.magenta;
                break;
            default:
                _displayColor = Color.white;
                break;
        }
        sprite.color = _displayColor;
        _bossController.VisibleColor = _displayColor;
        //color switching animation if desired
    }
}
