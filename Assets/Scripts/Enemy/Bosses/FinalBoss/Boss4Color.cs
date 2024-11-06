using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Boss4Color : AbstractColorState {
    Boss4Controller _bossController;
    [SerializeField] private ColorStates bossColor;
    [SerializeField] SpriteLibraryAsset[] spriteLibraries;

    protected void Start() {
        _bossController = GetComponent<Boss4Controller>();
        currentColor = bossColor;
        spriteLib.spriteLibraryAsset = spriteLibraries[(int)currentColor];
    }
    
    public override void colorShift(ColorStates newColor) {
        base.colorShift(newColor); //sets currentColor to newColor
        spriteLib.spriteLibraryAsset = spriteLibraries[(int)currentColor];
        //color switching animation if desired
    }
}
