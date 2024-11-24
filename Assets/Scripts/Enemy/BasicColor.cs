using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicColor : AbstractColorState {

    [Tooltip("True for bosses or anything else that does not have a sprite renderer on its main game object")]
    [SerializeField] bool _boss;
    [SerializeField] private ColorStates _color;
    private SpriteRenderer _sprite;

    private void Start() {
        currentColor = _color;
        _sprite = GetComponent<SpriteRenderer>();
        if (!_boss )
            colorShift(_color);
    }

    public override void colorShift(ColorStates newColor) {
        base.colorShift(newColor);
        switch (currentColor) {
            case ColorStates.white: _sprite.color = Color.white; break;
            case ColorStates.cyan: _sprite.color = Color.cyan; break;
            case ColorStates.yellow: _sprite.color = Color.yellow; break;
            case ColorStates.magenta: _sprite.color = Color.magenta; break;
            default: _sprite.color = Color.white; break;
        }
    }
}