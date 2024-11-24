using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Boss4Color : AbstractColorState {
    Boss4Controller _bossController;
    [SerializeField] private ColorStates bossColor;
    private List<SpriteRenderer> _colorSprites;
    private Color _visualColor;

    public Color VisualColor{ get { return _visualColor; } }

    private void Start() {
        _bossController = GetComponent<Boss4Controller>();
        currentColor = bossColor;
        _colorSprites = GetComponentsInChildren<SpriteRenderer>().ToList();
        List<SpriteRenderer> otherSprites = new List<SpriteRenderer>();
        for (int i = _colorSprites.Count - 1; i >= 0; i--)
            if (!_colorSprites[i].name.Contains("Color")) {
                otherSprites.Add(_colorSprites[i]);
                _colorSprites.RemoveAt(i);
            }
        _bossController.BossSprites = otherSprites.ToArray();
        colorShift(currentColor);
    }
    
    public override void colorShift(ColorStates newColor) {
        base.colorShift(newColor); //sets currentColor to newColor
        //color switching animation if desired
        switch (currentColor) {
            case ColorStates.cyan: _visualColor = Color.cyan; break;
            case ColorStates.yellow: _visualColor = Color.yellow; break;
            case ColorStates.magenta: _visualColor = Color.magenta; break;
            default: _visualColor = Color.cyan; break;
        }
        foreach (SpriteRenderer s in _colorSprites)
            s.color = _visualColor;
        _bossController.tr.startColor = _visualColor;
        _bossController.tr.endColor = _visualColor;
    }
}
