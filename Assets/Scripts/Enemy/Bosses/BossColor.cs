using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossColor : AbstractColorState {
    [SerializeField] private ColorStates bossColor;

    protected virtual void Start() { 
        currentColor = bossColor;
    }
}