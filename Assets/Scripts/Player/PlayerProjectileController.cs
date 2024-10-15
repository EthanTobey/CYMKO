using System.Collections;
using UnityEngine;

public class PlayerProjectileController : AbstractProjectileController {

    protected override void Start() { 
        base.Start();
        _personalTag = "Player";
        _targetTag = "Enemy";
        _color = ColorStates.yellow; //Player projectiles are inherently yellow
    }
}